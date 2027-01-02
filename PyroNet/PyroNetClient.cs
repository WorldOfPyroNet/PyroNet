using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.IO.Compression;
using System.Net.Sockets;
using System.Security.Cryptography;
using PyroNet.Connection.Frames;
using PyroNet.Connection.Transports;
using PyroNet.Crypto;
using PyroNet.Filters;
using PyroNet.Session;
using PyroNet.TL;

namespace PyroNet;

public sealed class RpcException(int errorCode, string errorMessage)
    : Exception($"Telegram RPC error {errorCode}: {errorMessage}")
{
    public int ErrorCode { get; } = errorCode;
    public string ErrorMessage { get; } = errorMessage;
}

public sealed record PyroNetOptions(
    string SessionName,
    int ApiId,
    string ApiHash,
    string? BotToken = null,
    string? PhoneNumber = null,
    string? SessionString = null,
    string DeviceModel = "PyroNet .NET",
    string SystemVersion = "1.0",
    string AppVersion = "1.0.0",
    bool EnableLogging = false,
    PyroNetLogLevel LogLevel = PyroNetLogLevel.Info);

/// <summary>
/// Pyrogram-style Telegram MTProto 2.0 client for .NET (supports Bot &amp; User sessions and real-time updates).
/// </summary>
public sealed partial class PyroNetClient : IAsyncDisposable
{
    private static readonly Dictionary<int, string> DcAddresses = new()
    {
        [1] = "149.154.175.50",
        [2] = "149.154.167.50",
        [3] = "149.154.175.100",
        [4] = "149.154.167.91",
        [5] = "149.154.171.5",
    };

    private readonly PyroNetOptions _options;
    private readonly FileSessionStore _sessionStore;
    private IFrame _frame = new AbridgedFrame(new TcpTransport());
    private readonly ConcurrentDictionary<long, TaskCompletionSource<byte[]>> _pendingRpcs = new();
    private readonly List<(Filter Filter, Func<PyroNetClient, PyroNet.TL.Message, Task> Handler)> _messageHandlers = [];
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly SemaphoreSlim _reconnectLock = new(1, 1);
    private MtProtoSession _session = new();
    private CancellationTokenSource? _lifecycleCts;
    private CancellationTokenSource? _recvCts;
    private Task? _recvLoop;
    private Task? _pingLoop;
    private long _sessionId;
    private long _lastMsgId;
    private bool _connectionInitialized;
    private volatile bool _stopping;

    public PyroNet.TL.Schema.PyroNetApi Api { get; }

    public event Func<ITLObject, Task>? OnRawUpdate;
    public event Func<NewMessageUpdate, Task>? OnMessage;
    public event Func<CallbackQueryUpdate, Task>? OnCallbackQuery;
    public event Func<GroupCallUpdate, Task>? OnGroupCallUpdate;
    public event Func<PhoneCallRequestedUpdate, Task>? OnPhoneCallRequested;
    public event Func<PhoneCallAcceptedUpdate, Task>? OnPhoneCallAccepted;
    public event Func<PhoneCallSignalingUpdate, Task>? OnPhoneCallSignaling;
    public event Func<PhoneCallDiscardedUpdate, Task>? OnPhoneCallDiscarded;

    public PyroNetClient(PyroNetOptions options)
    {
        _options = options;
        _sessionStore = new FileSessionStore(options.SessionName);
        _sessionId = RandomInt64();
        Api = new PyroNet.TL.Schema.PyroNetApi(this);
        if (options.EnableLogging && _logCallback is null)
        {
            EnableConsoleLogging(options.LogLevel);
        }
    }

    public void AddMessageHandler(Filter filter, Func<PyroNetClient, PyroNet.TL.Message, Task> handler)
        => _messageHandlers.Add((filter, handler));

    /// <summary>
    /// Exports the active session (DC, server address, and 256-byte auth key) as a portable URL-safe Base64 string.
    /// </summary>
    public string ExportSessionString() => StringSession.Export(_session);

    /// <summary>
    /// Connects to Telegram, generates or loads the MTProto auth key, authenticates if a bot token is provided,
    /// and starts the background receive and keepalive loops.
    /// </summary>
    public async Task StartAsync(CancellationToken ct = default)
    {
        _session = !string.IsNullOrWhiteSpace(_options.SessionString)
            ? StringSession.Import(_options.SessionString)
            : await _sessionStore.LoadAsync(ct);
        _session.SeqNo = 0;
        _connectionInitialized = false;
        Log(PyroNetLogLevel.Info, "Transport", $"Connecting to DC {_session.DcId} ({_session.ServerAddress}:{_session.Port})");
        await _frame.ConnectAsync(_session.ServerAddress, _session.Port, ct);

        if (_session.AuthKey.Length != 256)
        {
            Log(PyroNetLogLevel.Info, "Crypto", $"Generating new DH auth key for DC {_session.DcId}...");
            var dh = await AuthKeyGenerator.GenerateAsync(_frame, ct: ct);
            _session.AuthKey = dh.AuthKey;
            _session.AuthKeyId = dh.AuthKeyId;
            _session.Salt = dh.ServerSalt;
            _session.TimeOffset = dh.TimeOffset;
            await _sessionStore.SaveAsync(_session, ct);
            Log(PyroNetLogLevel.Info, "Crypto", $"Auth key generated (id=0x{_session.AuthKeyId:x16})");
        }
        else
        {
            Log(PyroNetLogLevel.Debug, "Crypto", $"Reusing session auth key (id=0x{_session.AuthKeyId:x16})");
        }

        _stopping = false;
        _lifecycleCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        _recvCts = CancellationTokenSource.CreateLinkedTokenSource(_lifecycleCts.Token);
        _recvLoop = Task.Run(() => ReceiveLoopAsync(_recvCts.Token), _recvCts.Token);

        if (!string.IsNullOrEmpty(_options.BotToken))
        {
            try
            {
                await InvokeAsync(new AuthImportBotAuthorization(_options.ApiId, _options.ApiHash, _options.BotToken), ct);
            }
            catch (RpcException ex) when (ex.ErrorCode == 303 && TryParseMigrateDc(ex.ErrorMessage, out var targetDc))
            {
                await SwitchDcAsync(targetDc, ct);
                await InvokeAsync(new AuthImportBotAuthorization(_options.ApiId, _options.ApiHash, _options.BotToken), ct);
            }
        }

        await _sessionStore.SaveAsync(_session, ct);
        _pingLoop = Task.Run(() => PingLoopAsync(_lifecycleCts.Token), _lifecycleCts.Token);

        try
        {
            await Api.Updates.GetStateAsync(ct);
        }
        catch
        {
        }

        Log(PyroNetLogLevel.Info, "Session", $"Connected and ready on DC {_session.DcId} (sessionId=0x{_sessionId:x16})");
        Console.WriteLine($"PyroNet installed successfully (DC {_session.DcId}).");
    }

    private static bool TryParseMigrateDc(string errorMessage, out ushort dcId)
    {
        dcId = 0;
        var idx = errorMessage.LastIndexOf('_');
        return idx >= 0 && ushort.TryParse(errorMessage[(idx + 1)..], out dcId);
    }

    public async Task SwitchDcAsync(ushort dcId, CancellationToken ct = default)
    {
        if (!DcAddresses.TryGetValue(dcId, out var addr))
            throw new NotSupportedException($"Unknown Telegram DC: {dcId}");

        Log(PyroNetLogLevel.Info, "Transport", $"Migrating from DC {_session.DcId} to DC {dcId} ({addr}:443)");

        if (_recvCts is not null)
        {
            await _recvCts.CancelAsync();
            if (_recvLoop is not null)
            {
                try { await _recvLoop; } catch (OperationCanceledException) { }
            }
            _recvCts.Dispose();
        }
        await _frame.DisposeAsync();
        _frame = new AbridgedFrame(new TcpTransport());

        _session.DcId = dcId;
        _session.ServerAddress = addr;
        _session.Port = 443;
        _session.AuthKey = [];
        _session.AuthKeyId = 0;
        _session.Salt = 0;
        _session.SeqNo = 0;
        _connectionInitialized = false;
        FailAllPendingRpcs(new IOException("DC migration in progress."));

        await _frame.ConnectAsync(_session.ServerAddress, _session.Port, ct);
        var dh = await AuthKeyGenerator.GenerateAsync(_frame, ct: ct);
        _session.AuthKey = dh.AuthKey;
        _session.AuthKeyId = dh.AuthKeyId;
        _session.Salt = dh.ServerSalt;
        _session.TimeOffset = dh.TimeOffset;
        await _sessionStore.SaveAsync(_session, ct);

        _recvCts = CancellationTokenSource.CreateLinkedTokenSource(_lifecycleCts?.Token ?? ct);
        _recvLoop = Task.Run(() => ReceiveLoopAsync(_recvCts.Token), _recvCts.Token);
    }

    private async Task ReconnectTransportAsync(IFrame failedTransport, bool fromReceiveLoop, CancellationToken ct)
    {
        await _reconnectLock.WaitAsync(ct);
        try
        {
            if (_stopping || ct.IsCancellationRequested || !ReferenceEquals(_frame, failedTransport))
                return;

            FailAllPendingRpcs(new IOException("Transport disconnected; reconnecting."));

            if (_recvCts is not null)
            {
                await _recvCts.CancelAsync();
                if (!fromReceiveLoop && _recvLoop is not null)
                {
                    try { await _recvLoop; } catch (OperationCanceledException) { }
                }
                _recvCts.Dispose();
            }

            await _frame.DisposeAsync();
            _frame = new AbridgedFrame(new TcpTransport());
            await _frame.ConnectAsync(_session.ServerAddress, _session.Port, ct);

            _sessionId = RandomInt64();
            _session.SeqNo = 0;
            _connectionInitialized = false;

            _recvCts = CancellationTokenSource.CreateLinkedTokenSource(_lifecycleCts?.Token ?? ct);
            _recvLoop = Task.Run(() => ReceiveLoopAsync(_recvCts.Token), _recvCts.Token);
            Log(PyroNetLogLevel.Info, "Transport", $"Reconnected to DC {_session.DcId} (sessionId=0x{_sessionId:x16})");
        }
        finally
        {
            _reconnectLock.Release();
        }
    }

    /// <summary>
    /// Requests a login verification code for <paramref name="phoneNumber"/>, automatically migrating DCs on 303 errors.
    /// </summary>
    public async Task<byte[]> SendCodeAsync(string phoneNumber, CancellationToken ct = default)
    {
        var req = new PyroNet.TL.Schema.AuthSendCodeFunc
        {
            PhoneNumber = phoneNumber,
            ApiId = _options.ApiId,
            ApiHash = _options.ApiHash,
            Settings = new PyroNet.TL.Schema.CodeSettings(),
        };
        try
        {
            return await InvokeAsync(req, ct);
        }
        catch (RpcException ex) when (ex.ErrorCode == 303 && TryParseMigrateDc(ex.ErrorMessage, out var targetDc))
        {
            await SwitchDcAsync(targetDc, ct);
            return await InvokeAsync(req, ct);
        }
    }

    /// <summary>
    /// Completes phone login with the OTP <paramref name="code"/> and <paramref name="phoneCodeHash"/> from <see cref="SendCodeAsync"/>.
    /// </summary>
    public async Task<byte[]> SignInAsync(string phoneNumber, string phoneCodeHash, string code, CancellationToken ct = default)
    {
        var res = await InvokeAsync(new PyroNet.TL.Schema.AuthSignInFunc
        {
            PhoneNumber = phoneNumber,
            PhoneCodeHash = phoneCodeHash,
            PhoneCode = code,
        }, ct);
        Console.WriteLine("PyroNet signed in successfully.");
        return res;
    }

    /// <summary>
    /// Verifies the account's Two-Step Verification (2FA) password using Telegram SRP-6a.
    /// </summary>
    public async Task<byte[]> CheckPasswordAsync(string password, CancellationToken ct = default)
    {
        var pwdBytes = await InvokeAsync(new PyroNet.TL.Schema.AccountGetPasswordFunc(), ct);
        var accountPassword = PyroNet.TL.Schema.TLRegistry.Read(new TLReader(pwdBytes)) as PyroNet.TL.Schema.AccountPassword
            ?? throw new InvalidOperationException("Unexpected response from account.getPassword.");
        var srp = SrpHelper.ComputeCheck(accountPassword, password);
        var res = await InvokeAsync(new PyroNet.TL.Schema.AuthCheckPasswordFunc { Password = srp }, ct);
        Console.WriteLine("PyroNet signed in with 2FA successfully.");
        return res;
    }

    public Task EditMessageAsync(ITLObject peer, int messageId, string text, CancellationToken ct = default)
        => InvokeAsync(new MessagesEditMessage(peer, messageId, text), ct);

    public Task DeleteMessagesAsync(int[] messageIds, bool revoke = true, CancellationToken ct = default)
        => InvokeAsync(new MessagesDeleteMessages(messageIds, revoke), ct);

    public Task AnswerCallbackQueryAsync(long queryId, string? text = null, bool showAlert = false, CancellationToken ct = default)
        => InvokeAsync(new MessagesAnswerCallbackQuery(queryId, text, showAlert), ct);

    public async Task<byte[]> InvokeAsync<TResponse>(ITLMethod<TResponse> method, CancellationToken ct = default)
    {
        const int maxRetries = 3;
        for (var attempt = 0; ; attempt++)
        {
            var writer = new TLWriter();
            var sentInit = false;
            if (!_connectionInitialized)
            {
                _connectionInitialized = true;
                sentInit = true;
                var init = new PyroNet.TL.Schema.InitConnectionFunc
                {
                    ApiId = _options.ApiId,
                    DeviceModel = _options.DeviceModel,
                    SystemVersion = _options.SystemVersion,
                    AppVersion = _options.AppVersion,
                    SystemLangCode = "en",
                    LangPack = "",
                    LangCode = "en",
                    Query = method,
                };
                writer.WriteUInt32(0xda9b0d0du);
                writer.WriteInt32(PyroNet.TL.Schema.SchemaLayer.Current);
                init.Write(writer);
            }
            else
            {
                method.Write(writer);
            }
            var body = writer.ToArray();

            var frame = _frame;
            var tcs = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var reg = ct.Register(() => tcs.TrySetCanceled(ct));
            try
            {
                var msgId = await SendEncryptedRpcAsync(body, tcs, ct);
                Log(PyroNetLogLevel.Debug, "RPC", $"-> {method.GetType().Name} (msgId={msgId})");
                return await tcs.Task;
            }
            catch (MtProtoBadMsgException ex) when (attempt < maxRetries && IsRetryableBadMsg(ex.ErrorCode))
            {
                if (sentInit) _connectionInitialized = false;
                if (ex.ErrorCode is 32 or 33)
                {
                    _sessionId = RandomInt64();
                    _session.SeqNo = 0;
                    _connectionInitialized = false;
                }
                Log(PyroNetLogLevel.Debug, "MTProto", $"Recovered from bad_msg_notification (code {ex.ErrorCode}); retrying {method.GetType().Name} ({attempt + 1}/{maxRetries}).");
            }
            catch (MtProtoBadMsgException ex)
            {
                throw new InvalidOperationException($"MTProto bad_msg_notification (code {ex.ErrorCode})", ex);
            }
            catch (Exception ex) when (attempt < maxRetries && !_stopping && ex is IOException or SocketException or ObjectDisposedException)
            {
                if (sentInit) _connectionInitialized = false;
                Log(PyroNetLogLevel.Info, "Transport", $"Connection lost ({ex.Message}); reconnecting and retrying {method.GetType().Name} ({attempt + 1}/{maxRetries})...");
                await ReconnectTransportAsync(frame, fromReceiveLoop: false, ct);
            }
        }
    }

    private static bool IsRetryableBadMsg(int code) => code is 16 or 17 or 32 or 33 or 48;

    private sealed class MtProtoBadMsgException(int errorCode) : Exception($"MTProto bad_msg_notification (code {errorCode})")
    {
        public int ErrorCode { get; } = errorCode;
    }

    public async Task<TResponse> CallAsync<TResponse>(ITLMethod<TResponse> method, CancellationToken ct = default)
    {
        var raw = await InvokeAsync(method, ct);
        var reader = new TLReader(raw);
        object result = typeof(TResponse) switch
        {
            var t when t == typeof(int) => reader.ReadInt32(),
            var t when t == typeof(long) => reader.ReadInt64(),
            var t when t == typeof(double) => reader.ReadDouble(),
            var t when t == typeof(string) => reader.ReadString(),
            var t when t == typeof(byte[]) => reader.ReadBytes(),
            var t when t == typeof(bool) => reader.ReadBool(),
            _ => PyroNet.TL.Schema.TLRegistry.Read(reader),
        };
        return (TResponse)result;
    }

    public Task SendMessageAsync(ITLObject peer, string text, CancellationToken ct = default)
        => InvokeAsync(new MessagesSendMessage(peer, text, RandomInt64()), ct);

    private static long RandomInt64()
    {
        Span<byte> buf = stackalloc byte[8];
        RandomNumberGenerator.Fill(buf);
        return BinaryPrimitives.ReadInt64LittleEndian(buf) & long.MaxValue;
    }

    private async Task<long> SendEncryptedRpcAsync(byte[] body, TaskCompletionSource<byte[]> tcs, CancellationToken ct)
    {
        if (_session.AuthKey.Length != 256)
            throw new InvalidOperationException("MTProto auth_key is not initialized. Complete DH key exchange or load a valid .pyronet.json session.");

        await _sendLock.WaitAsync(ct);
        try
        {
            var msgId = NextMessageId();
            _pendingRpcs[msgId] = tcs;
            await SendEncryptedCoreAsync(msgId, body, contentRelated: true, ct);
            return msgId;
        }
        finally
        {
            _sendLock.Release();
        }
    }

    private async Task SendEncryptedCoreAsync(long msgId, byte[] body, bool contentRelated, CancellationToken ct)
    {
        var seqNo = _session.SeqNo * 2 + (contentRelated ? 1 : 0);
        if (contentRelated) _session.SeqNo++;

        var inner = new TLWriter();
        inner.WriteInt64(_session.Salt);
        inner.WriteInt64(_sessionId);
        inner.WriteInt64(msgId);
        inner.WriteInt32(seqNo);
        inner.WriteInt32(body.Length);
        inner.WriteRaw(body);

        var raw = inner.ToArray();
        var padLen = (16 - (raw.Length % 16)) % 16;
        if (padLen < 12) padLen += 16;
        var padded = new byte[raw.Length + padLen];
        raw.CopyTo(padded, 0);
        RandomNumberGenerator.Fill(padded.AsSpan(raw.Length));

        var msgKey = MtProtoCrypto.ComputeMsgKey(_session.AuthKey, padded, x: 0);
        var (aesKey, aesIv) = MtProtoCrypto.DeriveKeys(_session.AuthKey, msgKey, x: 0);
        var encrypted = MtProtoCrypto.AesIgeEncrypt(padded, aesKey, aesIv);

        var packet = new byte[8 + 16 + encrypted.Length];
        BinaryPrimitives.WriteInt64LittleEndian(packet.AsSpan(0, 8), _session.AuthKeyId);
        msgKey.CopyTo(packet.AsSpan(8, 16));
        encrypted.CopyTo(packet.AsSpan(24));

        await _frame.SendPacketAsync(packet, ct);
    }

    private async Task ReceiveLoopAsync(CancellationToken ct)
    {
        var frame = _frame;
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var packet = await frame.ReceivePacketAsync(ct);
                if (packet.Length < 24 || _session.AuthKey.Length != 256) continue;

                var plaintext = DecryptPacket(packet);
                var reader = new TLReader(plaintext);
                _ = reader.ReadInt64(); // salt
                _ = reader.ReadInt64(); // session_id
                var msgId = reader.ReadInt64();
                var seqNo = reader.ReadInt32();
                var len = reader.ReadInt32();
                var payload = reader.ReadRaw(len);

                if ((seqNo & 1) != 0)
                {
                    _ = Task.Run(() => SendAckAsync(msgId, ct), ct);
                }

                if (_pendingRpcs.TryRemove(msgId, out var tcs))
                {
                    tcs.TrySetResult(payload);
                }
                else
                {
                    _ = Task.Run(() => DispatchPayloadAsync(payload, msgId), ct);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex) when (!_stopping && !ct.IsCancellationRequested)
            {
                Log(PyroNetLogLevel.Info, "Transport", $"Receive loop disconnected ({ex.Message}); reconnecting...");
                try
                {
                    await Task.Delay(500, _lifecycleCts?.Token ?? CancellationToken.None);
                    await ReconnectTransportAsync(frame, fromReceiveLoop: true, _lifecycleCts?.Token ?? CancellationToken.None);
                }
                catch
                {
                }
                break;
            }
        }
    }

    private byte[] DecryptPacket(byte[] packet)
    {
        if (packet.Length < 24 + 16)
        {
            throw new InvalidDataException($"Encrypted packet too short: {packet.Length} bytes.");
        }
        
        var msgKey = packet.AsSpan(8, 16);
        var (aesKey, aesIv) = MtProtoCrypto.DeriveKeys(_session.AuthKey, msgKey, x: 8);
        return MtProtoCrypto.AesIgeDecrypt(packet.AsSpan(24, (packet.Length - 24) & ~0xF), aesKey, aesIv);
    }

    private static byte[] Gunzip(byte[] compressed)
    {
        using var input = new MemoryStream(compressed);
        using var gzip = new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        gzip.CopyTo(output);
        return output.ToArray();
    }

    private async Task DispatchPayloadAsync(byte[] payload, long serverMsgId = 0)
    {
        if (payload.Length < 4) return;
        var constructor = BinaryPrimitives.ReadUInt32LittleEndian(payload.AsSpan(0, 4));

        if (constructor == 0x3072cfa1u) // gzip_packed
        {
            var r = new TLReader(payload);
            _ = r.ReadUInt32();
            await DispatchPayloadAsync(Gunzip(r.ReadBytes()), serverMsgId);
            return;
        }

        if (constructor == 0x9ec20908u) // new_session_created
        {
            var r = new TLReader(payload);
            var nsc = PyroNet.TL.Schema.NewSessionCreated.Read(r);
            _session.Salt = nsc.ServerSalt;
            Log(PyroNetLogLevel.Debug, "Session", $"New session created (salt=0x{_session.Salt:x16})");
            return;
        }

        if (constructor == 0x73f1f8dcu) // msg_container
        {
            var r = new TLReader(payload);
            _ = r.ReadUInt32();
            var count = r.ReadInt32();
            for (var i = 0; i < count; i++)
            {
                var innerMsgId = r.ReadInt64();
                _ = r.ReadInt32(); // seqno
                var bytes = r.ReadInt32();
                await DispatchPayloadAsync(r.ReadRaw(bytes), innerMsgId);
            }
            return;
        }

        if (constructor == 0xa7eff811u || constructor == 0xedab447bu) // bad_msg_notification / bad_server_salt
        {
            var r = new TLReader(payload);
            _ = r.ReadUInt32();
            var badMsgId = r.ReadInt64();
            _ = r.ReadInt32(); // seqno
            var errorCode = r.ReadInt32();
            if (constructor == 0xedab447bu)
            {
                _session.Salt = r.ReadInt64();
            }
            else if (errorCode is 16 or 17 && serverMsgId != 0)
            {
                _session.TimeOffset = (serverMsgId >> 32) - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                _lastMsgId = 0;
            }
            if (_pendingRpcs.TryRemove(badMsgId, out var tcs))
            {
                if (IsRetryableBadMsg(errorCode) || constructor == 0xedab447bu)
                    tcs.TrySetException(new MtProtoBadMsgException(errorCode));
                else
                    tcs.TrySetException(new InvalidOperationException($"MTProto bad_msg_notification (code {errorCode})"));
            }
            return;
        }

        if (constructor == 0xf35c6d01u) // rpc_result
        {
            var r = new TLReader(payload);
            _ = r.ReadUInt32();
            var reqMsgId = r.ReadInt64();
            var inner = r.ReadRaw(r.Remaining);

            if (inner.Length >= 4 && BinaryPrimitives.ReadUInt32LittleEndian(inner.AsSpan(0, 4)) == 0x3072cfa1u)
            {
                var gz = new TLReader(inner);
                _ = gz.ReadUInt32();
                inner = Gunzip(gz.ReadBytes());
            }

            if (_pendingRpcs.TryRemove(reqMsgId, out var tcs))
            {
                if (inner.Length >= 4 && BinaryPrimitives.ReadUInt32LittleEndian(inner.AsSpan(0, 4)) == 0x2144ca19u)
                {
                    var err = new TLReader(inner);
                    _ = err.ReadUInt32();
                    var code = err.ReadInt32();
                    var msg = err.ReadString();
                    tcs.TrySetException(new RpcException(code, msg));
                }
                else
                {
                    tcs.TrySetResult(inner);
                }
            }
            return;
        }

        await DispatchUpdateAsync(payload);
    }

    private void FailAllPendingRpcs(Exception ex)
    {
        foreach (var kv in _pendingRpcs)
        {
            if (_pendingRpcs.TryRemove(kv.Key, out var pending))
                pending.TrySetException(ex);
        }
    }

    private async Task SendAckAsync(long msgId, CancellationToken ct)
    {
        try
        {
            var ack = new PyroNet.TL.Schema.MsgsAck { MsgIds = [msgId] };
            var w = new TLWriter();
            ack.Write(w);
            await _sendLock.WaitAsync(ct);
            try
            {
                await SendEncryptedCoreAsync(NextMessageId(), w.ToArray(), contentRelated: false, ct);
            }
            finally
            {
                _sendLock.Release();
            }
        }
        catch
        {
        }
    }

    private async Task PingLoopAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        while (await timer.WaitForNextTickAsync(ct))
        {
            try
            {
                await InvokeAsync(new PyroNet.TL.Schema.PingDelayDisconnectFunc
                {
                    PingId = RandomInt64(),
                    DisconnectDelay = 75,
                }, ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
            }
        }
    }

    private async Task DispatchUpdateAsync(byte[] payload)
    {
        if (payload.Length < 4) return;
        var constructor = BinaryPrimitives.ReadUInt32LittleEndian(payload.AsSpan(0, 4));
        if (constructor == 0x8e5c0a42u && OnPhoneCallSignaling is not null)
        {
            var r = new TLReader(payload);
            _ = r.ReadUInt32();
            var callId = r.ReadInt64();
            var data = r.ReadBytes();
            await OnPhoneCallSignaling(new PhoneCallSignalingUpdate(callId, data));
            return;
        }

        try
        {
            var obj = PyroNet.TL.Schema.TLRegistry.Read(new TLReader(payload));
            await HandleDecodedUpdateAsync(obj);
            if (OnRawUpdate is not null)
            {
                await OnRawUpdate(obj);
            }
        }
        catch (NotSupportedException)
        {
        }
    }

    private async Task HandleDecodedUpdateAsync(ITLObject obj)
    {
        switch (obj)
        {
            case PyroNet.TL.Schema.Updates u:
                CacheSchemaPeers(u.Users, u.Chats);
                foreach (var item in u.UpdatesValue) await HandleSingleUpdateAsync(item);
                break;
            case PyroNet.TL.Schema.UpdatesCombined uc:
                CacheSchemaPeers(uc.Users, uc.Chats);
                foreach (var item in uc.Updates) await HandleSingleUpdateAsync(item);
                break;
            case PyroNet.TL.Schema.UpdateShort us:
                await HandleSingleUpdateAsync(us.Update);
                break;
            case PyroNet.TL.Schema.UpdateShortMessage sm:
                await DispatchManagedMessageAsync(new PyroNet.TL.Message(
                    sm.Id,
                    new PyroNet.TL.Chat(sm.UserId, PyroNet.TL.ChatType.Private, string.Empty),
                    new PyroNet.TL.User(sm.UserId, 0, string.Empty),
                    sm.Message,
                    DateTimeOffset.FromUnixTimeSeconds(sm.Date),
                    IsOutgoing: sm.Out));
                break;
            case PyroNet.TL.Schema.UpdateShortChatMessage scm:
                await DispatchManagedMessageAsync(new PyroNet.TL.Message(
                    scm.Id,
                    new PyroNet.TL.Chat(-scm.ChatId, PyroNet.TL.ChatType.Group, string.Empty),
                    new PyroNet.TL.User(scm.FromId, 0, string.Empty),
                    scm.Message,
                    DateTimeOffset.FromUnixTimeSeconds(scm.Date),
                    IsOutgoing: scm.Out));
                break;
            case PyroNet.TL.Schema.IUpdate single:
                await HandleSingleUpdateAsync(single);
                break;
        }
    }

    private async Task HandleSingleUpdateAsync(PyroNet.TL.Schema.IUpdate update)
    {
        switch (update)
        {
            case PyroNet.TL.Schema.UpdateNewMessage unm when unm.Message is PyroNet.TL.Schema.Message m:
                await DispatchSchemaMessageAsync(m);
                break;
            case PyroNet.TL.Schema.UpdateNewChannelMessage uncm when uncm.Message is PyroNet.TL.Schema.Message m:
                await DispatchSchemaMessageAsync(m);
                break;
            case PyroNet.TL.Schema.UpdateBotCallbackQuery cb when OnCallbackQuery is not null:
                var peerId = PeerToChatId(cb.Peer);
                var dataStr = cb.Data is not null ? System.Text.Encoding.UTF8.GetString(cb.Data) : string.Empty;
                var query = new PyroNet.TL.CallbackQuery(
                    cb.QueryId,
                    new PyroNet.TL.User(cb.UserId, 0, string.Empty),
                    new PyroNet.TL.Message(cb.MsgId, new PyroNet.TL.Chat(peerId, PyroNet.TL.ChatType.Private, string.Empty), null, string.Empty, DateTimeOffset.UtcNow),
                    dataStr);
                await OnCallbackQuery(new CallbackQueryUpdate(query));
                break;
            case PyroNet.TL.Schema.UpdatePhoneCallSignalingData sig when OnPhoneCallSignaling is not null:
                await OnPhoneCallSignaling(new PhoneCallSignalingUpdate(sig.PhoneCallId, sig.Data));
                break;
            case PyroNet.TL.Schema.UpdatePhoneCall upc:
                await DispatchPhoneCallUpdateAsync(upc.PhoneCall);
                break;
            case PyroNet.TL.Schema.UpdateGroupCall ugc when OnGroupCallUpdate is not null:
                var gcChatId = ugc.Peer is not null ? PeerToChatId(ugc.Peer) : 0L;
                switch (ugc.Call)
                {
                    case PyroNet.TL.Schema.GroupCall gc:
                        await OnGroupCallUpdate(new GroupCallUpdate(gcChatId, new InputGroupCall(gc.Id, gc.AccessHash), Discarded: false));
                        break;
                    case PyroNet.TL.Schema.GroupCallDiscarded gcd:
                        await OnGroupCallUpdate(new GroupCallUpdate(gcChatId, new InputGroupCall(gcd.Id, gcd.AccessHash), Discarded: true));
                        break;
                }
                break;
        }
    }

    private async Task DispatchPhoneCallUpdateAsync(PyroNet.TL.Schema.IPhoneCall call)
    {
        switch (call)
        {
            case PyroNet.TL.Schema.PhoneCallRequested req when OnPhoneCallRequested is not null:
                await OnPhoneCallRequested(new PhoneCallRequestedUpdate(req.Id, req.AccessHash, req.AdminId, req.GAHash, ToProtocol(req.Protocol)));
                break;
            case PyroNet.TL.Schema.PhoneCallAccepted acc when OnPhoneCallAccepted is not null:
                await OnPhoneCallAccepted(new PhoneCallAcceptedUpdate(acc.Id, acc.AccessHash, acc.GB, ToProtocol(acc.Protocol)));
                break;
            case PyroNet.TL.Schema.PhoneCallDiscarded disc when OnPhoneCallDiscarded is not null:
                await OnPhoneCallDiscarded(new PhoneCallDiscardedUpdate(disc.Id, disc.Reason?.GetType().Name ?? string.Empty));
                break;
        }
    }

    private static PyroNet.TL.PhoneCallProtocol ToProtocol(PyroNet.TL.Schema.IPhoneCallProtocol protocol)
        => protocol is PyroNet.TL.Schema.PhoneCallProtocol p
            ? new PyroNet.TL.PhoneCallProtocol(p.UdpP2p, p.UdpReflector, p.MinLayer, p.MaxLayer, p.LibraryVersions.ToArray())
            : new PyroNet.TL.PhoneCallProtocol(true, true, 65, 92, []);

    private Task DispatchSchemaMessageAsync(PyroNet.TL.Schema.Message m)
    {
        var (chatId, chatType) = m.PeerId switch
        {
            PyroNet.TL.Schema.PeerUser pu => (pu.UserId, PyroNet.TL.ChatType.Private),
            PyroNet.TL.Schema.PeerChat pc => (-pc.ChatId, PyroNet.TL.ChatType.Group),
            PyroNet.TL.Schema.PeerChannel pch => (-1000000000000 - pch.ChannelId, PyroNet.TL.ChatType.Supergroup),
            _ => (0L, PyroNet.TL.ChatType.Private),
        };

        var fromId = m.FromId switch
        {
            PyroNet.TL.Schema.PeerUser pu => pu.UserId,
            _ => chatId > 0 ? chatId : 0L,
        };

        int? replyId = m.ReplyTo is PyroNet.TL.Schema.MessageReplyHeader hdr ? hdr.ReplyToMsgId : null;

        var msg = new PyroNet.TL.Message(
            m.Id,
            new PyroNet.TL.Chat(chatId, chatType, string.Empty),
            fromId != 0 ? new PyroNet.TL.User(fromId, 0, string.Empty) : null,
            m.MessageValue,
            DateTimeOffset.FromUnixTimeSeconds(m.Date),
            ReplyToMessageId: replyId,
            IsOutgoing: m.Out,
            HasMedia: m.Media is not null);

        return DispatchManagedMessageAsync(msg);
    }

    private async Task DispatchManagedMessageAsync(PyroNet.TL.Message msg)
    {
        foreach (var (filter, handler) in _messageHandlers)
        {
            if (filter.Matches(msg))
            {
                try
                {
                    await handler(this, msg);
                }
                catch (Exception ex)
                {
                    Log(PyroNetLogLevel.Error, "Handler", $"Handler error: {ex.Message}");
                    Console.Error.WriteLine($"[PyroNet handler error] {ex.Message}");
                }
            }
        }
        if (OnMessage is not null)
        {
            await OnMessage(new NewMessageUpdate(msg.Chat.Id, msg.FromUser?.Id ?? 0, msg.Text));
        }
    }

    private void CacheSchemaPeers(IEnumerable<PyroNet.TL.Schema.IUser> users, IEnumerable<PyroNet.TL.Schema.IChat> chats)
    {
        foreach (var u in users)
        {
            if (u is PyroNet.TL.Schema.User user && user.AccessHash.HasValue)
                CacheUserAccessHash(user.Id, user.AccessHash.Value);
        }
        foreach (var c in chats)
        {
            if (c is PyroNet.TL.Schema.Channel ch && ch.AccessHash.HasValue)
                CacheChannelAccessHash(ch.Id, ch.AccessHash.Value);
        }
    }

    private static long PeerToChatId(PyroNet.TL.Schema.IPeer peer) => peer switch
    {
        PyroNet.TL.Schema.PeerUser pu => pu.UserId,
        PyroNet.TL.Schema.PeerChat pc => -pc.ChatId,
        PyroNet.TL.Schema.PeerChannel pch => -1000000000000 - pch.ChannelId,
        _ => 0L,
    };

    private long NextMessageId()
    {
        var unixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + _session.TimeOffset;
        var msgId = (unixSeconds << 32) | ((long)DateTimeOffset.UtcNow.Millisecond << 22);
        msgId &= ~3L;
        if (msgId <= _lastMsgId) msgId = _lastMsgId + 4;
        _lastMsgId = msgId;
        return msgId;
    }

    public async Task StopAsync()
    {
        _stopping = true;
        if (_lifecycleCts is not null)
        {
            await _lifecycleCts.CancelAsync();
            if (_recvLoop is not null)
            {
                try { await _recvLoop; } catch (OperationCanceledException) { }
            }
            if (_pingLoop is not null)
            {
                try { await _pingLoop; } catch (OperationCanceledException) { }
            }
        }
        await _sessionStore.SaveAsync(_session);
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync();
        await _frame.DisposeAsync();
        _recvCts?.Dispose();
        _lifecycleCts?.Dispose();
    }
}
