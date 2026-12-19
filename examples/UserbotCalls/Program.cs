using System.Collections.Concurrent;
using System.Diagnostics;
using NTgCalls;
using PyroNet;
using PyroNet.Filters;
using PyroNet.TL.Schema;

static void Log(string level, string message)
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [{level}] {message}");
}

// Enable native NTgCalls and PyroNet logs before creating clients.
NTgCallsClient.SetLogCallback(log =>
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [NTG-NATIVE] [{log.Level}] [{log.Source}] {log.File}:{log.Line} {log.Message}");
});

PyroNetClient.EnableConsoleLogging(PyroNetLogLevel.Debug);

var apiId = int.TryParse(Environment.GetEnvironmentVariable("TELEGRAM_API_ID"), out var id) ? id : 123456;
var apiHash = Environment.GetEnvironmentVariable("TELEGRAM_API_HASH") ?? "your_api_hash";
var sessionString = Environment.GetEnvironmentVariable("TELEGRAM_SESSION") ?? "your_pyronet_string_session";

Log("INFO", $"NTgCalls Version: {NTgCallsClient.Version} (ping: {NTgCallsClient.Ping()})");
var proto = NTgCallsClient.GetProtocol();
Log("INFO", $"Protocol: min={proto.MinLayer}, max={proto.MaxLayer}, versions={string.Join(", ", proto.LibraryVersions)}");
var devices = NTgCallsClient.GetMediaDevices();
Log("INFO", $"Devices: mic={devices.Microphone.Count}, speaker={devices.Speaker.Count}, camera={devices.Camera.Count}, screen={devices.Screen.Count}");

using var ntg = new NTgCallsClient();
var activeCalls = new ConcurrentDictionary<long, (IInputGroupCall Call, bool HasVideo)>();

ntg.OnConnectionChange((chatId, state) =>
{
    Log("NTG", $"chat={chatId} connection: {state.Kind} -> {state.State}");
});

ntg.OnStreamEnd((chatId, type, device) =>
{
    Log("NTG", $"chat={chatId} stream ended: {type} ({device})");
});

await using var client = new PyroNetClient(new PyroNetOptions(
    SessionName: "userbot_calls",
    ApiId: apiId,
    ApiHash: apiHash,
    SessionString: sessionString));

await client.StartAsync();

var fullSelf = await client.Api.Users.GetFullUserAsync(new InputUserSelf()) as UsersUserFull;
var me = fullSelf?.Users.OfType<User>().FirstOrDefault();
var myId = me?.Id ?? 0;
Log("INFO", $"Userbot signed in as: {me?.FirstName} {me?.LastName} (@{me?.Username}, ID={myId})");

if (args.Contains("--check"))
{
    return;
}

static Filter Cmd(string name) => Filter.Command(name, '.') | Filter.Command(name);

async Task StartOrSwitchStreamAsync(PyroNetClient c, PyroNet.TL.Message msg, bool withVideo)
{
    var parts = (msg.Text ?? string.Empty).Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    var query = parts.Length > 1 ? parts[1].Trim() : string.Empty;
    if (string.IsNullOrWhiteSpace(query))
    {
        await msg.ReplyAsync(c, withVideo
            ? "Usage: .vplay <YouTube URL or search query>"
            : "Usage: .play <YouTube URL or search query>");
        return;
    }

    var chatId = msg.Chat.Id;
    Log("CMD", $"{(withVideo ? ".vplay" : ".play")} chat={chatId} query=\"{query}\"");

    string title;
    string audioUrl;
    string? videoUrl = null;

    if (File.Exists(query))
    {
        title = Path.GetFileName(query);
        audioUrl = query;
        if (withVideo)
            videoUrl = query;
    }
    else
    {
        (title, audioUrl, videoUrl) = await ResolveYoutubeAsync(query, withVideo);
    }

    Log("YT", $"Resolved \"{title}\" (video={(videoUrl is not null)})");

    var audioInput = File.Exists(audioUrl)
        ? $"ffmpeg -nostdin -thread_queue_size 1024 -i \"{audioUrl}\" -vn -sn -dn -af aresample=async=1:first_pts=0 -loglevel error -f s16le -ac 2 -ar 48000 pipe:1"
        : $"ffmpeg -nostdin -thread_queue_size 1024 -safe 0 -protocol_whitelist file,http,https,tcp,tls -i \"{WriteConcatFile(chatId, "audio", audioUrl)}\" -vn -sn -dn -af aresample=async=1:first_pts=0 -loglevel error -f s16le -ac 2 -ar 48000 pipe:1";

    string? videoInput = null;
    if (withVideo && videoUrl is not null)
    {
        videoInput = File.Exists(videoUrl)
            ? $"ffmpeg -nostdin -thread_queue_size 1024 -i \"{videoUrl}\" -an -sn -dn -loglevel error -f rawvideo -r 30 -pix_fmt yuv420p -vf scale=1280:720:flags=bilinear pipe:1"
            : $"ffmpeg -nostdin -thread_queue_size 1024 -safe 0 -protocol_whitelist file,http,https,tcp,tls -i \"{WriteConcatFile(chatId, "video", videoUrl)}\" -an -sn -dn -loglevel error -f rawvideo -r 30 -pix_fmt yuv420p -vf scale=1280:720:flags=bilinear pipe:1";
    }

    // Format.Pcm / Format.I420 tell NTgCalls to read raw frames directly instead of probing for a container header.
    // Encoder = "software" avoids hardware encoder artifacts (e.g. h264_d3d12va on some Windows GPUs).
    var media = new MediaDescription
    {
        Microphone = new AudioDescription
        {
            MediaSource = MediaSource.Shell,
            Format = Format.Pcm,
            Input = audioInput,
            SampleRate = 48000,
            ChannelCount = 2,
        },
        Camera = videoInput is not null
            ? new VideoDescription
            {
                MediaSource = MediaSource.Shell,
                Format = Format.I420,
                Encoder = "software",
                Input = videoInput,
                Width = 1280,
                Height = 720,
                Fps = 30,
            }
            : null,
    };

    if (activeCalls.TryGetValue(chatId, out var existing) && existing.HasVideo == withVideo)
    {
        // Already in the call with the same media mode: swap stream sources without rejoining.
        ntg.SetStreamSources(chatId, StreamMode.Capture, media);
        Log("NTG", $"chat={chatId} switched stream to \"{title}\"");
    }
    else
    {
        // Switching between audio-only and video requires rejoining so Telegram updates videoStopped.
        if (activeCalls.TryRemove(chatId, out var old))
        {
            ntg.Stop(chatId);
            await c.LeaveGroupCallAsync(old.Call);
        }

        var call = await ResolveOrCreateGroupCallAsync(c, chatId);
        activeCalls[chatId] = (call, withVideo);

        // 1. Create local WebRTC offer, 2. Attach media sources, 3. Join on Telegram, 4. Apply Telegram's transport params.
        var offerJson = ntg.CreateCall(chatId);
        Log("NTG", $"chat={chatId} created offer ({offerJson.Length} bytes)");

        ntg.SetStreamSources(chatId, StreamMode.Capture, media);

        var updates = await c.JoinGroupCallAsync(
            call,
            joinAsChatId: myId,
            webrtcParamsJson: offerJson,
            muted: false,
            videoStopped: !withVideo);

        var transportParams = ExtractCallParams(updates)
            ?? throw new InvalidOperationException("No UpdateGroupCallConnection returned by Telegram.");

        ntg.Connect(chatId, transportParams, isPresentation: false);
        Log("NTG", $"chat={chatId} connected & streaming \"{title}\"");
    }

    await msg.ReplyAsync(c, $"Playing {(withVideo ? "Video + Audio" : "Audio")}: {title}");
}

client.AddMessageHandler(Cmd("ping"), async (c, msg) =>
{
    try
    {
        Log("CMD", $".ping in chat={msg.Chat.Id}");
        await msg.ReplyAsync(c, $"Pong! NTgCalls {NTgCallsClient.Version} ready.");
    }
    catch (Exception ex)
    {
        Log("ERR", $".ping failed: {ex.Message}");
    }
});

client.AddMessageHandler(Cmd("play"), async (c, msg) =>
{
    try
    {
        await StartOrSwitchStreamAsync(c, msg, withVideo: false);
    }
    catch (Exception ex)
    {
        Log("ERR", $".play failed: {ex.Message}");
        await msg.ReplyAsync(c, $"Error: {ex.Message}");
    }
});

client.AddMessageHandler(Cmd("vplay"), async (c, msg) =>
{
    try
    {
        await StartOrSwitchStreamAsync(c, msg, withVideo: true);
    }
    catch (Exception ex)
    {
        Log("ERR", $".vplay failed: {ex.Message}");
        await msg.ReplyAsync(c, $"Error: {ex.Message}");
    }
});

client.AddMessageHandler(Cmd("pause"), async (c, msg) =>
{
    var ok = ntg.Pause(msg.Chat.Id);
    Log("CMD", $".pause chat={msg.Chat.Id} -> {ok}");
    await msg.ReplyAsync(c, ok ? "Paused." : "Nothing playing.");
});

client.AddMessageHandler(Cmd("resume"), async (c, msg) =>
{
    var ok = ntg.Resume(msg.Chat.Id);
    Log("CMD", $".resume chat={msg.Chat.Id} -> {ok}");
    await msg.ReplyAsync(c, ok ? "Resumed." : "Nothing paused.");
});

client.AddMessageHandler(Cmd("mute"), async (c, msg) =>
{
    var ok = ntg.Mute(msg.Chat.Id);
    Log("CMD", $".mute chat={msg.Chat.Id} -> {ok}");
    await msg.ReplyAsync(c, ok ? "Muted." : "Mute unchanged.");
});

client.AddMessageHandler(Cmd("unmute"), async (c, msg) =>
{
    var ok = ntg.Unmute(msg.Chat.Id);
    Log("CMD", $".unmute chat={msg.Chat.Id} -> {ok}");
    await msg.ReplyAsync(c, ok ? "Unmuted." : "Unmute unchanged.");
});

client.AddMessageHandler(Cmd("leave"), async (c, msg) =>
{
    try
    {
        var chatId = msg.Chat.Id;
        Log("CMD", $".leave chat={chatId}");
        ntg.Stop(chatId);
        if (activeCalls.TryRemove(chatId, out var active))
        {
            await c.LeaveGroupCallAsync(active.Call);
        }
        await msg.ReplyAsync(c, "Left group call.");
    }
    catch (Exception ex)
    {
        Log("ERR", $".leave failed: {ex.Message}");
    }
});

Log("INFO", "UserbotCalls is running. Commands: .ping, .play <yt>, .vplay <yt>, .pause, .resume, .mute, .unmute, .leave");
Console.ReadLine();

// Write the stream URL to a local .ffconcat file so Windows cmd.exe (used by MediaSource.Shell)
// does not expand or strip %XX% sequences inside long YouTube URLs.
static string WriteConcatFile(long chatId, string kind, string url)
{
    var path = Path.Combine(Path.GetTempPath(), $"ntg_{kind}_{chatId}.ffconcat");
    var escaped = url.Replace("'", "'\\''");
    File.WriteAllText(path, $"ffconcat version 1.0\nfile '{escaped}'\n");
    return path;
}

static async Task<(string Title, string AudioUrl, string? VideoUrl)> ResolveYoutubeAsync(string query, bool withVideo)
{
    var target = query.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                 query.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
        ? query
        : $"ytsearch1:{query}";

    var format = withVideo
        ? "bestvideo[height<=720]+bestaudio/bestvideo+bestaudio/best"
        : "bestaudio/best";

    var psi = new ProcessStartInfo("yt-dlp")
    {
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = true,
    };
    psi.ArgumentList.Add("--no-update");
    psi.ArgumentList.Add("--no-warnings");
    psi.ArgumentList.Add("--no-playlist");
    psi.ArgumentList.Add("--print");
    psi.ArgumentList.Add("%(title)s");
    psi.ArgumentList.Add("-f");
    psi.ArgumentList.Add(format);
    psi.ArgumentList.Add("-g");
    psi.ArgumentList.Add(target);

    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(25));
    using var proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start yt-dlp.");
    proc.StandardInput.Close();

    var stdoutTask = proc.StandardOutput.ReadToEndAsync(cts.Token);
    var stderrTask = proc.StandardError.ReadToEndAsync(cts.Token);
    await proc.WaitForExitAsync(cts.Token);
    var stdout = await stdoutTask;
    var stderr = await stderrTask;

    if (proc.ExitCode != 0)
        throw new InvalidOperationException($"yt-dlp failed: {stderr.Trim()}");

    var lines = stdout.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
    if (lines.Length < 2)
        throw new InvalidOperationException("No stream URL returned by yt-dlp.");

    var title = lines[0];
    if (!withVideo)
        return (title, lines[1], null);

    var videoUrl = lines[1];
    var audioUrl = lines.Length >= 3 ? lines[2] : lines[1];
    return (title, audioUrl, videoUrl);
}

static async Task<IInputGroupCall> ResolveOrCreateGroupCallAsync(PyroNetClient client, long chatId)
{
    var peer = client.ResolvePeer(chatId);
    if (peer is InputPeerChannel channelPeer)
    {
        var full = await client.Api.Channels.GetFullChannelAsync(
            new InputChannel { ChannelId = channelPeer.ChannelId, AccessHash = channelPeer.AccessHash });
        if (full is MessagesChatFull { FullChat: ChannelFull { Call: IInputGroupCall existing } })
            return existing;
    }
    else if (peer is InputPeerChat chatPeer)
    {
        var full = await client.Api.Messages.GetFullChatAsync(chatPeer.ChatId);
        if (full is MessagesChatFull { FullChat: ChatFull { Call: IInputGroupCall existing } })
            return existing;
    }

    var created = await client.CreateGroupCallAsync(chatId, title: "PyroNet + NTgCalls");
    return ExtractInputGroupCall(created)
        ?? throw new InvalidOperationException("Failed to resolve or create group call.");
}

static IInputGroupCall? ExtractInputGroupCall(IUpdates updates)
{
    var list = updates switch
    {
        Updates u => u.UpdatesValue,
        UpdatesCombined uc => uc.Updates,
        _ => null,
    };
    if (list is null) return null;

    foreach (var upd in list)
    {
        if (upd is UpdateGroupCall { Call: GroupCall gc })
            return new InputGroupCall { Id = gc.Id, AccessHash = gc.AccessHash };
    }
    return null;
}

static string? ExtractCallParams(IUpdates updates)
{
    var list = updates switch
    {
        Updates u => u.UpdatesValue,
        UpdatesCombined uc => uc.Updates,
        _ => null,
    };
    if (list is null) return null;

    foreach (var upd in list)
    {
        if (upd is UpdateGroupCallConnection { Params: DataJSON data })
            return data.Data;
    }
    return null;
}
