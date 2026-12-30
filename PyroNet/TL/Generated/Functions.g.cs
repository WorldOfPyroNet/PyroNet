using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed class ReqPqFunc : ITLMethod<IResPQ>
{
    public uint ConstructorId => 0x60469778u;
    public byte[] Nonce { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteRaw(Nonce);
    }
}

public sealed class ReqPqMultiFunc : ITLMethod<IResPQ>
{
    public uint ConstructorId => 0xbe7e8ef1u;
    public byte[] Nonce { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteRaw(Nonce);
    }
}

public sealed class ReqDHParamsFunc : ITLMethod<IServerDHParams>
{
    public uint ConstructorId => 0xd712e4beu;
    public byte[] Nonce { get; set; } = [];
    public byte[] ServerNonce { get; set; } = [];
    public string P { get; set; } = string.Empty;
    public string Q { get; set; } = string.Empty;
    public long PublicKeyFingerprint { get; set; }
    public string EncryptedData { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteRaw(Nonce);
        writer.WriteRaw(ServerNonce);
        writer.WriteString(P);
        writer.WriteString(Q);
        writer.WriteInt64(PublicKeyFingerprint);
        writer.WriteString(EncryptedData);
    }
}

public sealed class SetClientDHParamsFunc : ITLMethod<ISetClientDHParamsAnswer>
{
    public uint ConstructorId => 0xf5045f1fu;
    public byte[] Nonce { get; set; } = [];
    public byte[] ServerNonce { get; set; } = [];
    public string EncryptedData { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteRaw(Nonce);
        writer.WriteRaw(ServerNonce);
        writer.WriteString(EncryptedData);
    }
}

public sealed class DestroyAuthKeyFunc : ITLMethod<IDestroyAuthKeyRes>
{
    public uint ConstructorId => 0xd1435160u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class RpcDropAnswerFunc : ITLMethod<IRpcDropAnswer>
{
    public uint ConstructorId => 0x58e4a740u;
    public long ReqMsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ReqMsgId);
    }
}

public sealed class GetFutureSaltsFunc : ITLMethod<IFutureSalts>
{
    public uint ConstructorId => 0xb921bd04u;
    public int Num { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Num);
    }
}

public sealed class PingFunc : ITLMethod<IPong>
{
    public uint ConstructorId => 0x7abe77ecu;
    public long PingId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(PingId);
    }
}

public sealed class PingDelayDisconnectFunc : ITLMethod<IPong>
{
    public uint ConstructorId => 0xf3427b8cu;
    public long PingId { get; set; }
    public int DisconnectDelay { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(PingId);
        writer.WriteInt32(DisconnectDelay);
    }
}

public sealed class DestroySessionFunc : ITLMethod<IDestroySessionRes>
{
    public uint ConstructorId => 0xe7512126u;
    public long SessionId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(SessionId);
    }
}

public sealed class InvokeAfterMsgFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0xcb9f372du;
    public long MsgId { get; set; }
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(MsgId);
        Query.Write(writer);
    }
}

public sealed class InvokeAfterMsgsFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0x3dc4b4f0u;
    public List<long> MsgIds { get; set; } = [];
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(MsgIds.Count);
        foreach (var item_0 in MsgIds)
        {
            writer.WriteInt64(item_0);
        }
        Query.Write(writer);
    }
}

public sealed class InitConnectionFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0xc1cd5ea9u;
    public int ApiId { get; set; }
    public string DeviceModel { get; set; } = string.Empty;
    public string SystemVersion { get; set; } = string.Empty;
    public string AppVersion { get; set; } = string.Empty;
    public string SystemLangCode { get; set; } = string.Empty;
    public string LangPack { get; set; } = string.Empty;
    public string LangCode { get; set; } = string.Empty;
    public IInputClientProxy? Proxy { get; set; }
    public IJSONValue? Params { get; set; }
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Proxy is not null) flags |= 1 << 0;
        if (Params is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteInt32(ApiId);
        writer.WriteString(DeviceModel);
        writer.WriteString(SystemVersion);
        writer.WriteString(AppVersion);
        writer.WriteString(SystemLangCode);
        writer.WriteString(LangPack);
        writer.WriteString(LangCode);
        if (Proxy is not null)
        {
            Proxy.Write(writer);
        }
        if (Params is not null)
        {
            Params.Write(writer);
        }
        Query.Write(writer);
    }
}

public sealed class InvokeWithLayerFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0xda9b0d0du;
    public int Layer { get; set; }
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Layer);
        Query.Write(writer);
    }
}

public sealed class InvokeWithoutUpdatesFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0xbf9459b7u;
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Query.Write(writer);
    }
}

public sealed class InvokeWithMessagesRangeFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0x365275f2u;
    public IMessageRange Range { get; set; } = null!;
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Range.Write(writer);
        Query.Write(writer);
    }
}

public sealed class InvokeWithTakeoutFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0xaca9fd2eu;
    public long TakeoutId { get; set; }
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(TakeoutId);
        Query.Write(writer);
    }
}

public sealed class InvokeWithBusinessConnectionFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0xdd289f8eu;
    public string ConnectionId { get; set; } = string.Empty;
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(ConnectionId);
        Query.Write(writer);
    }
}

public sealed class InvokeWithGooglePlayIntegrityFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0x1df92984u;
    public string Nonce { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Nonce);
        writer.WriteString(Token);
        Query.Write(writer);
    }
}

public sealed class InvokeWithApnsSecretFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0x0dae54f8u;
    public string Nonce { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Nonce);
        writer.WriteString(Secret);
        Query.Write(writer);
    }
}

public sealed class InvokeWithReCaptchaFunc : ITLMethod<ITLObject>
{
    public uint ConstructorId => 0xadbb0f94u;
    public string Token { get; set; } = string.Empty;
    public ITLObject Query { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Token);
        Query.Write(writer);
    }
}

public sealed class AuthSendCodeFunc : ITLMethod<IAuthSentCode>
{
    public uint ConstructorId => 0xa677244fu;
    public string PhoneNumber { get; set; } = string.Empty;
    public int ApiId { get; set; }
    public string ApiHash { get; set; } = string.Empty;
    public ICodeSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        writer.WriteInt32(ApiId);
        writer.WriteString(ApiHash);
        Settings.Write(writer);
    }
}

public sealed class AuthSignUpFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0xaac7b717u;
    public bool NoJoinedNotifications { get; set; }
    public bool AutoCodeEntry { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (NoJoinedNotifications) flags |= 1 << 0;
        if (AutoCodeEntry) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
        writer.WriteString(FirstName);
        writer.WriteString(LastName);
    }
}

public sealed class AuthSignInFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0x8d52a951u;
    public bool AutoCodeEntry { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public string? PhoneCode { get; set; }
    public IEmailVerification? EmailVerification { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (AutoCodeEntry) flags |= 1 << 2;
        if (PhoneCode is not null) flags |= 1 << 0;
        if (EmailVerification is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
        if (PhoneCode is not null)
        {
            writer.WriteString(PhoneCode);
        }
        if (EmailVerification is not null)
        {
            EmailVerification.Write(writer);
        }
    }
}

public sealed class AuthLogOutFunc : ITLMethod<IAuthLoggedOut>
{
    public uint ConstructorId => 0x3e72ba19u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AuthResetAuthorizationsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x9fab0d1au;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AuthExportAuthorizationFunc : ITLMethod<IAuthExportedAuthorization>
{
    public uint ConstructorId => 0xe5bfffcdu;
    public int DcId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(DcId);
    }
}

public sealed class AuthImportAuthorizationFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0xa57a7dadu;
    public long Id { get; set; }
    public byte[] Bytes { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Id);
        writer.WriteBytes(Bytes);
    }
}

public sealed class AuthBindTempAuthKeyFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xcdd42a05u;
    public long PermAuthKeyId { get; set; }
    public long Nonce { get; set; }
    public int ExpiresAt { get; set; }
    public byte[] EncryptedMessage { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(PermAuthKeyId);
        writer.WriteInt64(Nonce);
        writer.WriteInt32(ExpiresAt);
        writer.WriteBytes(EncryptedMessage);
    }
}

public sealed class AuthImportBotAuthorizationFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0x67a3ff2cu;
    public int Flags { get; set; }
    public int ApiId { get; set; }
    public string ApiHash { get; set; } = string.Empty;
    public string BotAuthToken { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Flags);
        writer.WriteInt32(ApiId);
        writer.WriteString(ApiHash);
        writer.WriteString(BotAuthToken);
    }
}

public sealed class AuthCheckPasswordFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0xd18b4d16u;
    public IInputCheckPasswordSRP Password { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Password.Write(writer);
    }
}

public sealed class AuthRequestPasswordRecoveryFunc : ITLMethod<IAuthPasswordRecovery>
{
    public uint ConstructorId => 0xd897bc66u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AuthRecoverPasswordFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0x37096c70u;
    public string Code { get; set; } = string.Empty;
    public IAccountPasswordInputSettings? NewSettings { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (NewSettings is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Code);
        if (NewSettings is not null)
        {
            NewSettings.Write(writer);
        }
    }
}

public sealed class AuthResendCodeFunc : ITLMethod<IAuthSentCode>
{
    public uint ConstructorId => 0xcae47523u;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public string? Reason { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Reason is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
        if (Reason is not null)
        {
            writer.WriteString(Reason);
        }
    }
}

public sealed class AuthCancelCodeFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1f040578u;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
    }
}

public sealed class AuthDropTempAuthKeysFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8e48a188u;
    public List<long> ExceptAuthKeys { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(ExceptAuthKeys.Count);
        foreach (var item_0 in ExceptAuthKeys)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class AuthExportLoginTokenFunc : ITLMethod<IAuthLoginToken>
{
    public uint ConstructorId => 0xb7e085feu;
    public int ApiId { get; set; }
    public string ApiHash { get; set; } = string.Empty;
    public List<long> ExceptIds { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(ApiId);
        writer.WriteString(ApiHash);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(ExceptIds.Count);
        foreach (var item_0 in ExceptIds)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class AuthImportLoginTokenFunc : ITLMethod<IAuthLoginToken>
{
    public uint ConstructorId => 0x95ac5ce4u;
    public byte[] Token { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBytes(Token);
    }
}

public sealed class AuthAcceptLoginTokenFunc : ITLMethod<IAuthorization>
{
    public uint ConstructorId => 0xe894ad4du;
    public byte[] Token { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBytes(Token);
    }
}

public sealed class AuthCheckRecoveryPasswordFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x0d36bf79u;
    public string Code { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Code);
    }
}

public sealed class AuthImportWebTokenAuthorizationFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0x2db873a9u;
    public int ApiId { get; set; }
    public string ApiHash { get; set; } = string.Empty;
    public string WebAuthToken { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(ApiId);
        writer.WriteString(ApiHash);
        writer.WriteString(WebAuthToken);
    }
}

public sealed class AuthRequestFirebaseSmsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8e39261eu;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public string? SafetyNetToken { get; set; }
    public string? PlayIntegrityToken { get; set; }
    public string? IosPushSecret { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (SafetyNetToken is not null) flags |= 1 << 0;
        if (PlayIntegrityToken is not null) flags |= 1 << 2;
        if (IosPushSecret is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
        if (SafetyNetToken is not null)
        {
            writer.WriteString(SafetyNetToken);
        }
        if (PlayIntegrityToken is not null)
        {
            writer.WriteString(PlayIntegrityToken);
        }
        if (IosPushSecret is not null)
        {
            writer.WriteString(IosPushSecret);
        }
    }
}

public sealed class AuthResetLoginEmailFunc : ITLMethod<IAuthSentCode>
{
    public uint ConstructorId => 0x7e960193u;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
    }
}

public sealed class AuthReportMissingCodeFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xcb9deff6u;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public string Mnc { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
        writer.WriteString(Mnc);
    }
}

public sealed class AuthCheckPaidAuthFunc : ITLMethod<IAuthSentCode>
{
    public uint ConstructorId => 0x56e59f9cu;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public long FormId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
        writer.WriteInt64(FormId);
    }
}

public sealed class AuthInitPasskeyLoginFunc : ITLMethod<IAuthPasskeyLoginOptions>
{
    public uint ConstructorId => 0x518ad0b7u;
    public int ApiId { get; set; }
    public string ApiHash { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(ApiId);
        writer.WriteString(ApiHash);
    }
}

public sealed class AuthFinishPasskeyLoginFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0x9857ad07u;
    public IInputPasskeyCredential Credential { get; set; } = null!;
    public int? FromDcId { get; set; }
    public long? FromAuthKeyId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (FromDcId is not null) flags |= 1 << 0;
        if (FromAuthKeyId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Credential.Write(writer);
        if (FromDcId is not null)
        {
            writer.WriteInt32(FromDcId.Value);
        }
        if (FromAuthKeyId is not null)
        {
            writer.WriteInt64(FromAuthKeyId.Value);
        }
    }
}

public sealed class AuthCancelWebTokenAuthorizationFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x490dada1u;
    public string WebAuthToken { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(WebAuthToken);
    }
}

public sealed class AuthInitFirebasePnvLoginFunc : ITLMethod<IAuthFirebasePnvIntent>
{
    public uint ConstructorId => 0x644f15c0u;
    public List<long>? ExceptIds { get; set; }
    public int ApiId { get; set; }
    public string ApiHash { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ExceptIds is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (ExceptIds is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(ExceptIds.Count);
            foreach (var item_0 in ExceptIds)
            {
                writer.WriteInt64(item_0);
            }
        }
        writer.WriteInt32(ApiId);
        writer.WriteString(ApiHash);
    }
}

public sealed class AuthFinishFirebasePnvLoginFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0x2c85094cu;
    public string GoogleToken { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(GoogleToken);
    }
}

public sealed class AuthFirebasePnvSignUpFunc : ITLMethod<IAuthAuthorization>
{
    public uint ConstructorId => 0x783f6b56u;
    public bool NoJoinedNotifications { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (NoJoinedNotifications) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(FirstName);
        writer.WriteString(LastName);
    }
}

public sealed class AccountRegisterDeviceFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xec86017au;
    public bool NoMuted { get; set; }
    public int TokenType { get; set; }
    public string Token { get; set; } = string.Empty;
    public bool AppSandbox { get; set; }
    public byte[] Secret { get; set; } = [];
    public List<long> OtherUids { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (NoMuted) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt32(TokenType);
        writer.WriteString(Token);
        writer.WriteBool(AppSandbox);
        writer.WriteBytes(Secret);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(OtherUids.Count);
        foreach (var item_0 in OtherUids)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class AccountUnregisterDeviceFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x6a0d3206u;
    public int TokenType { get; set; }
    public string Token { get; set; } = string.Empty;
    public List<long> OtherUids { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(TokenType);
        writer.WriteString(Token);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(OtherUids.Count);
        foreach (var item_0 in OtherUids)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class AccountUpdateNotifySettingsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x84be5b93u;
    public IInputNotifyPeer Peer { get; set; } = null!;
    public IInputPeerNotifySettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        Settings.Write(writer);
    }
}

public sealed class AccountGetNotifySettingsFunc : ITLMethod<IPeerNotifySettings>
{
    public uint ConstructorId => 0x12b3ad31u;
    public IInputNotifyPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class AccountResetNotifySettingsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xdb7e1747u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountUpdateProfileFunc : ITLMethod<IUser>
{
    public uint ConstructorId => 0x78515775u;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? About { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (FirstName is not null) flags |= 1 << 0;
        if (LastName is not null) flags |= 1 << 1;
        if (About is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        if (FirstName is not null)
        {
            writer.WriteString(FirstName);
        }
        if (LastName is not null)
        {
            writer.WriteString(LastName);
        }
        if (About is not null)
        {
            writer.WriteString(About);
        }
    }
}

public sealed class AccountUpdateStatusFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x6628562cu;
    public bool Offline { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBool(Offline);
    }
}

public sealed class AccountGetWallPapersFunc : ITLMethod<IAccountWallPapers>
{
    public uint ConstructorId => 0x07967d36u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountReportPeerFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xc5ba3d86u;
    public IInputPeer Peer { get; set; } = null!;
    public IReportReason Reason { get; set; } = null!;
    public string Message { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        Reason.Write(writer);
        writer.WriteString(Message);
    }
}

public sealed class AccountCheckUsernameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x2714d86cu;
    public string Username { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Username);
    }
}

public sealed class AccountUpdateUsernameFunc : ITLMethod<IUser>
{
    public uint ConstructorId => 0x3e0bdd7cu;
    public string Username { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Username);
    }
}

public sealed class AccountGetPrivacyFunc : ITLMethod<IAccountPrivacyRules>
{
    public uint ConstructorId => 0xdadbc950u;
    public IInputPrivacyKey Key { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Key.Write(writer);
    }
}

public sealed class AccountSetPrivacyFunc : ITLMethod<IAccountPrivacyRules>
{
    public uint ConstructorId => 0xc9f81ce8u;
    public IInputPrivacyKey Key { get; set; } = null!;
    public List<IInputPrivacyRule> Rules { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Key.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Rules.Count);
        foreach (var item_0 in Rules)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class AccountDeleteAccountFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xa2c0cf74u;
    public string Reason { get; set; } = string.Empty;
    public IInputCheckPasswordSRP? Password { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Password is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Reason);
        if (Password is not null)
        {
            Password.Write(writer);
        }
    }
}

public sealed class AccountGetAccountTTLFunc : ITLMethod<IAccountDaysTTL>
{
    public uint ConstructorId => 0x08fc711du;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountSetAccountTTLFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x2442485eu;
    public IAccountDaysTTL Ttl { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Ttl.Write(writer);
    }
}

public sealed class AccountSendChangePhoneCodeFunc : ITLMethod<IAuthSentCode>
{
    public uint ConstructorId => 0x82574ae5u;
    public string PhoneNumber { get; set; } = string.Empty;
    public ICodeSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        Settings.Write(writer);
    }
}

public sealed class AccountChangePhoneFunc : ITLMethod<IUser>
{
    public uint ConstructorId => 0x70c32edbu;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public string PhoneCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
        writer.WriteString(PhoneCode);
    }
}

public sealed class AccountUpdateDeviceLockedFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x38df3532u;
    public int Period { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Period);
    }
}

public sealed class AccountGetAuthorizationsFunc : ITLMethod<IAccountAuthorizations>
{
    public uint ConstructorId => 0xe320c158u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountResetAuthorizationFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xdf77f3bcu;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountGetPasswordFunc : ITLMethod<IAccountPassword>
{
    public uint ConstructorId => 0x548a30f5u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountGetPasswordSettingsFunc : ITLMethod<IAccountPasswordSettings>
{
    public uint ConstructorId => 0x9cd4eaf9u;
    public IInputCheckPasswordSRP Password { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Password.Write(writer);
    }
}

public sealed class AccountUpdatePasswordSettingsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xa59b102fu;
    public IInputCheckPasswordSRP Password { get; set; } = null!;
    public IAccountPasswordInputSettings NewSettings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Password.Write(writer);
        NewSettings.Write(writer);
    }
}

public sealed class AccountSendConfirmPhoneCodeFunc : ITLMethod<IAuthSentCode>
{
    public uint ConstructorId => 0x1b3faa88u;
    public string Hash { get; set; } = string.Empty;
    public ICodeSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Hash);
        Settings.Write(writer);
    }
}

public sealed class AccountConfirmPhoneFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x5f2178c3u;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public string PhoneCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneCodeHash);
        writer.WriteString(PhoneCode);
    }
}

public sealed class AccountGetTmpPasswordFunc : ITLMethod<IAccountTmpPassword>
{
    public uint ConstructorId => 0x449e0b51u;
    public IInputCheckPasswordSRP Password { get; set; } = null!;
    public int Period { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Password.Write(writer);
        writer.WriteInt32(Period);
    }
}

public sealed class AccountGetWebAuthorizationsFunc : ITLMethod<IAccountWebAuthorizations>
{
    public uint ConstructorId => 0x182e6d6fu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountResetWebAuthorizationFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x2d01b9efu;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountResetWebAuthorizationsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x682d2594u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountGetAllSecureValuesFunc : ITLMethod<List<ISecureValue>>
{
    public uint ConstructorId => 0xb288bc7du;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountGetSecureValueFunc : ITLMethod<List<ISecureValue>>
{
    public uint ConstructorId => 0x73665bc2u;
    public List<ISecureValueType> Types { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Types.Count);
        foreach (var item_0 in Types)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class AccountSaveSecureValueFunc : ITLMethod<ISecureValue>
{
    public uint ConstructorId => 0x899fe31du;
    public IInputSecureValue Value { get; set; } = null!;
    public long SecureSecretId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Value.Write(writer);
        writer.WriteInt64(SecureSecretId);
    }
}

public sealed class AccountDeleteSecureValueFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb880bc4bu;
    public List<ISecureValueType> Types { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Types.Count);
        foreach (var item_0 in Types)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class AccountGetAuthorizationFormFunc : ITLMethod<IAccountAuthorizationForm>
{
    public uint ConstructorId => 0xa929597au;
    public long BotId { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string PublicKey { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(BotId);
        writer.WriteString(Scope);
        writer.WriteString(PublicKey);
    }
}

public sealed class AccountAcceptAuthorizationFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf3ed4c73u;
    public long BotId { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string PublicKey { get; set; } = string.Empty;
    public List<ISecureValueHash> ValueHashes { get; set; } = [];
    public ISecureCredentialsEncrypted Credentials { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(BotId);
        writer.WriteString(Scope);
        writer.WriteString(PublicKey);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(ValueHashes.Count);
        foreach (var item_0 in ValueHashes)
        {
            item_0.Write(writer);
        }
        Credentials.Write(writer);
    }
}

public sealed class AccountSendVerifyPhoneCodeFunc : ITLMethod<IAuthSentCode>
{
    public uint ConstructorId => 0xa5a356f9u;
    public string PhoneNumber { get; set; } = string.Empty;
    public ICodeSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        Settings.Write(writer);
    }
}

public sealed class AccountVerifyPhoneFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4dd3a7f6u;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public string PhoneCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
        writer.WriteString(PhoneCode);
    }
}

public sealed class AccountSendVerifyEmailCodeFunc : ITLMethod<IAccountSentEmailCode>
{
    public uint ConstructorId => 0x98e037bbu;
    public IEmailVerifyPurpose Purpose { get; set; } = null!;
    public string Email { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Purpose.Write(writer);
        writer.WriteString(Email);
    }
}

public sealed class AccountVerifyEmailFunc : ITLMethod<IAccountEmailVerified>
{
    public uint ConstructorId => 0x032da4cfu;
    public IEmailVerifyPurpose Purpose { get; set; } = null!;
    public IEmailVerification Verification { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Purpose.Write(writer);
        Verification.Write(writer);
    }
}

public sealed class AccountInitTakeoutSessionFunc : ITLMethod<IAccountTakeout>
{
    public uint ConstructorId => 0x8ef3eab0u;
    public bool Contacts { get; set; }
    public bool MessageUsers { get; set; }
    public bool MessageChats { get; set; }
    public bool MessageMegagroups { get; set; }
    public bool MessageChannels { get; set; }
    public bool Files { get; set; }
    public long? FileMaxSize { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Contacts) flags |= 1 << 0;
        if (MessageUsers) flags |= 1 << 1;
        if (MessageChats) flags |= 1 << 2;
        if (MessageMegagroups) flags |= 1 << 3;
        if (MessageChannels) flags |= 1 << 4;
        if (Files) flags |= 1 << 5;
        if (FileMaxSize is not null) flags |= 1 << 5;
        writer.WriteInt32(flags);
        if (FileMaxSize is not null)
        {
            writer.WriteInt64(FileMaxSize.Value);
        }
    }
}

public sealed class AccountFinishTakeoutSessionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1d2652eeu;
    public bool Success { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Success) flags |= 1 << 0;
        writer.WriteInt32(flags);
    }
}

public sealed class AccountConfirmPasswordEmailFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8fdf1920u;
    public string Code { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Code);
    }
}

public sealed class AccountResendPasswordEmailFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x7a7f2a15u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountCancelPasswordEmailFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xc1cbd5b6u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountGetContactSignUpNotificationFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x9f07c728u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountSetContactSignUpNotificationFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xcff43f61u;
    public bool Silent { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBool(Silent);
    }
}

public sealed class AccountGetNotifyExceptionsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x53577479u;
    public bool CompareSound { get; set; }
    public bool CompareStories { get; set; }
    public IInputNotifyPeer? Peer { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (CompareSound) flags |= 1 << 1;
        if (CompareStories) flags |= 1 << 2;
        if (Peer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
    }
}

public sealed class AccountGetWallPaperFunc : ITLMethod<IWallPaper>
{
    public uint ConstructorId => 0xfc8ddbeau;
    public IInputWallPaper Wallpaper { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Wallpaper.Write(writer);
    }
}

public sealed class AccountUploadWallPaperFunc : ITLMethod<IWallPaper>
{
    public uint ConstructorId => 0xe39a8f03u;
    public bool ForChat { get; set; }
    public IInputFile File { get; set; } = null!;
    public string MimeType { get; set; } = string.Empty;
    public IWallPaperSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ForChat) flags |= 1 << 0;
        writer.WriteInt32(flags);
        File.Write(writer);
        writer.WriteString(MimeType);
        Settings.Write(writer);
    }
}

public sealed class AccountSaveWallPaperFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x6c5a5b37u;
    public IInputWallPaper Wallpaper { get; set; } = null!;
    public bool Unsave { get; set; }
    public IWallPaperSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Wallpaper.Write(writer);
        writer.WriteBool(Unsave);
        Settings.Write(writer);
    }
}

public sealed class AccountInstallWallPaperFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xfeed5769u;
    public IInputWallPaper Wallpaper { get; set; } = null!;
    public IWallPaperSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Wallpaper.Write(writer);
        Settings.Write(writer);
    }
}

public sealed class AccountResetWallPapersFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xbb3b9804u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountGetAutoDownloadSettingsFunc : ITLMethod<IAccountAutoDownloadSettings>
{
    public uint ConstructorId => 0x56da0b3fu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountSaveAutoDownloadSettingsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x76f36233u;
    public bool Low { get; set; }
    public bool High { get; set; }
    public IAutoDownloadSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Low) flags |= 1 << 0;
        if (High) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Settings.Write(writer);
    }
}

public sealed class AccountUploadThemeFunc : ITLMethod<IDocument>
{
    public uint ConstructorId => 0x1c3db333u;
    public IInputFile File { get; set; } = null!;
    public IInputFile? Thumb { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Thumb is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        File.Write(writer);
        if (Thumb is not null)
        {
            Thumb.Write(writer);
        }
        writer.WriteString(FileName);
        writer.WriteString(MimeType);
    }
}

public sealed class AccountCreateThemeFunc : ITLMethod<ITheme>
{
    public uint ConstructorId => 0x652e4400u;
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public IInputDocument? Document { get; set; }
    public List<IInputThemeSettings>? Settings { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Document is not null) flags |= 1 << 2;
        if (Settings is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        writer.WriteString(Slug);
        writer.WriteString(Title);
        if (Document is not null)
        {
            Document.Write(writer);
        }
        if (Settings is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Settings.Count);
            foreach (var item_0 in Settings)
            {
                item_0.Write(writer);
            }
        }
    }
}

public sealed class AccountUpdateThemeFunc : ITLMethod<ITheme>
{
    public uint ConstructorId => 0x2bf40cccu;
    public string Format { get; set; } = string.Empty;
    public IInputTheme Theme { get; set; } = null!;
    public string? Slug { get; set; }
    public string? Title { get; set; }
    public IInputDocument? Document { get; set; }
    public List<IInputThemeSettings>? Settings { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Slug is not null) flags |= 1 << 0;
        if (Title is not null) flags |= 1 << 1;
        if (Document is not null) flags |= 1 << 2;
        if (Settings is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        writer.WriteString(Format);
        Theme.Write(writer);
        if (Slug is not null)
        {
            writer.WriteString(Slug);
        }
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
        if (Document is not null)
        {
            Document.Write(writer);
        }
        if (Settings is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Settings.Count);
            foreach (var item_0 in Settings)
            {
                item_0.Write(writer);
            }
        }
    }
}

public sealed class AccountSaveThemeFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf257106cu;
    public IInputTheme Theme { get; set; } = null!;
    public bool Unsave { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Theme.Write(writer);
        writer.WriteBool(Unsave);
    }
}

public sealed class AccountInstallThemeFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xc727bb3bu;
    public bool Dark { get; set; }
    public IInputTheme? Theme { get; set; }
    public string? Format { get; set; }
    public IBaseTheme? BaseTheme { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Dark) flags |= 1 << 0;
        if (Theme is not null) flags |= 1 << 1;
        if (Format is not null) flags |= 1 << 2;
        if (BaseTheme is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        if (Theme is not null)
        {
            Theme.Write(writer);
        }
        if (Format is not null)
        {
            writer.WriteString(Format);
        }
        if (BaseTheme is not null)
        {
            BaseTheme.Write(writer);
        }
    }
}

public sealed class AccountGetThemeFunc : ITLMethod<ITheme>
{
    public uint ConstructorId => 0x3a5869ecu;
    public string Format { get; set; } = string.Empty;
    public IInputTheme Theme { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Format);
        Theme.Write(writer);
    }
}

public sealed class AccountGetThemesFunc : ITLMethod<IAccountThemes>
{
    public uint ConstructorId => 0x7206e458u;
    public string Format { get; set; } = string.Empty;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Format);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountSetContentSettingsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb574b16bu;
    public bool SensitiveEnabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (SensitiveEnabled) flags |= 1 << 0;
        writer.WriteInt32(flags);
    }
}

public sealed class AccountGetContentSettingsFunc : ITLMethod<IAccountContentSettings>
{
    public uint ConstructorId => 0x8b9b4daeu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountGetMultiWallPapersFunc : ITLMethod<List<IWallPaper>>
{
    public uint ConstructorId => 0x65ad71dcu;
    public List<IInputWallPaper> Wallpapers { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Wallpapers.Count);
        foreach (var item_0 in Wallpapers)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class AccountGetGlobalPrivacySettingsFunc : ITLMethod<IGlobalPrivacySettings>
{
    public uint ConstructorId => 0xeb2b4cf6u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountSetGlobalPrivacySettingsFunc : ITLMethod<IGlobalPrivacySettings>
{
    public uint ConstructorId => 0x1edaaac2u;
    public IGlobalPrivacySettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Settings.Write(writer);
    }
}

public sealed class AccountReportProfilePhotoFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xfa8cc6f5u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputPhoto PhotoId { get; set; } = null!;
    public IReportReason Reason { get; set; } = null!;
    public string Message { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        PhotoId.Write(writer);
        Reason.Write(writer);
        writer.WriteString(Message);
    }
}

public sealed class AccountResetPasswordFunc : ITLMethod<IAccountResetPasswordResult>
{
    public uint ConstructorId => 0x9308ce1bu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountDeclinePasswordResetFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4c9409f6u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountGetChatThemesFunc : ITLMethod<IAccountThemes>
{
    public uint ConstructorId => 0xd638de89u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountSetAuthorizationTTLFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xbf899aa0u;
    public int AuthorizationTtlDays { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(AuthorizationTtlDays);
    }
}

public sealed class AccountChangeAuthorizationSettingsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x40f48462u;
    public bool Confirmed { get; set; }
    public long Hash { get; set; }
    public bool? EncryptedRequestsDisabled { get; set; }
    public bool? CallRequestsDisabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Confirmed) flags |= 1 << 3;
        if (EncryptedRequestsDisabled is not null) flags |= 1 << 0;
        if (CallRequestsDisabled is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteInt64(Hash);
        if (EncryptedRequestsDisabled is not null)
        {
            writer.WriteBool(EncryptedRequestsDisabled.Value);
        }
        if (CallRequestsDisabled is not null)
        {
            writer.WriteBool(CallRequestsDisabled.Value);
        }
    }
}

public sealed class AccountGetSavedRingtonesFunc : ITLMethod<IAccountSavedRingtones>
{
    public uint ConstructorId => 0xe1902288u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountSaveRingtoneFunc : ITLMethod<IAccountSavedRingtone>
{
    public uint ConstructorId => 0x3dea5b03u;
    public IInputDocument Id { get; set; } = null!;
    public bool Unsave { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        writer.WriteBool(Unsave);
    }
}

public sealed class AccountUploadRingtoneFunc : ITLMethod<IDocument>
{
    public uint ConstructorId => 0x831a83a2u;
    public IInputFile File { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        File.Write(writer);
        writer.WriteString(FileName);
        writer.WriteString(MimeType);
    }
}

public sealed class AccountUpdateEmojiStatusFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xfbd3de6bu;
    public IEmojiStatus EmojiStatus { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        EmojiStatus.Write(writer);
    }
}

public sealed class AccountGetDefaultEmojiStatusesFunc : ITLMethod<IAccountEmojiStatuses>
{
    public uint ConstructorId => 0xd6753386u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountGetRecentEmojiStatusesFunc : ITLMethod<IAccountEmojiStatuses>
{
    public uint ConstructorId => 0x0f578105u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountClearRecentEmojiStatusesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x18201aaeu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountReorderUsernamesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xef500eabu;
    public List<string> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class AccountToggleUsernameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x58d6b376u;
    public string Username { get; set; } = string.Empty;
    public bool Active { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Username);
        writer.WriteBool(Active);
    }
}

public sealed class AccountGetDefaultProfilePhotoEmojisFunc : ITLMethod<IEmojiList>
{
    public uint ConstructorId => 0xe2750328u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountGetDefaultGroupPhotoEmojisFunc : ITLMethod<IEmojiList>
{
    public uint ConstructorId => 0x915860aeu;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountGetAutoSaveSettingsFunc : ITLMethod<IAccountAutoSaveSettings>
{
    public uint ConstructorId => 0xadcbbcdau;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountSaveAutoSaveSettingsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xd69b8361u;
    public bool Users { get; set; }
    public bool Chats { get; set; }
    public bool Broadcasts { get; set; }
    public IInputPeer? Peer { get; set; }
    public IAutoSaveSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Users) flags |= 1 << 0;
        if (Chats) flags |= 1 << 1;
        if (Broadcasts) flags |= 1 << 2;
        if (Peer is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        Settings.Write(writer);
    }
}

public sealed class AccountDeleteAutoSaveExceptionsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x53bc0020u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountInvalidateSignInCodesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xca8ae8bau;
    public List<string> Codes { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Codes.Count);
        foreach (var item_0 in Codes)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class AccountUpdateColorFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x684d214eu;
    public bool ForProfile { get; set; }
    public IPeerColor? Color { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ForProfile) flags |= 1 << 1;
        if (Color is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        if (Color is not null)
        {
            Color.Write(writer);
        }
    }
}

public sealed class AccountGetDefaultBackgroundEmojisFunc : ITLMethod<IEmojiList>
{
    public uint ConstructorId => 0xa60ab9ceu;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountGetChannelDefaultEmojiStatusesFunc : ITLMethod<IAccountEmojiStatuses>
{
    public uint ConstructorId => 0x7727a7d5u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountGetChannelRestrictedStatusEmojisFunc : ITLMethod<IEmojiList>
{
    public uint ConstructorId => 0x35a9e0d5u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountUpdateBusinessWorkHoursFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4b00e066u;
    public IBusinessWorkHours? BusinessWorkHours { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (BusinessWorkHours is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (BusinessWorkHours is not null)
        {
            BusinessWorkHours.Write(writer);
        }
    }
}

public sealed class AccountUpdateBusinessLocationFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x9e6b131au;
    public IInputGeoPoint? GeoPoint { get; set; }
    public string? Address { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (GeoPoint is not null) flags |= 1 << 1;
        if (Address is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (GeoPoint is not null)
        {
            GeoPoint.Write(writer);
        }
        if (Address is not null)
        {
            writer.WriteString(Address);
        }
    }
}

public sealed class AccountUpdateBusinessGreetingMessageFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x66cdafc4u;
    public IInputBusinessGreetingMessage? Message { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Message is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Message is not null)
        {
            Message.Write(writer);
        }
    }
}

public sealed class AccountUpdateBusinessAwayMessageFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xa26a7fa5u;
    public IInputBusinessAwayMessage? Message { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Message is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Message is not null)
        {
            Message.Write(writer);
        }
    }
}

public sealed class AccountUpdateConnectedBotFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x66a08c7eu;
    public bool Deleted { get; set; }
    public IBusinessBotRights? Rights { get; set; }
    public IInputUser Bot { get; set; } = null!;
    public IInputBusinessBotRecipients Recipients { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Deleted) flags |= 1 << 1;
        if (Rights is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Rights is not null)
        {
            Rights.Write(writer);
        }
        Bot.Write(writer);
        Recipients.Write(writer);
    }
}

public sealed class AccountGetConnectedBotsFunc : ITLMethod<IAccountConnectedBots>
{
    public uint ConstructorId => 0x4ea4c80fu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountGetBotBusinessConnectionFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x76a86270u;
    public string ConnectionId { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(ConnectionId);
    }
}

public sealed class AccountUpdateBusinessIntroFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xa614d034u;
    public IInputBusinessIntro? Intro { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Intro is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Intro is not null)
        {
            Intro.Write(writer);
        }
    }
}

public sealed class AccountToggleConnectedBotPausedFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x646e1097u;
    public IInputPeer Peer { get; set; } = null!;
    public bool Paused { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBool(Paused);
    }
}

public sealed class AccountDisablePeerConnectedBotFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x5e437ed9u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class AccountUpdateBirthdayFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xcc6e0c11u;
    public IBirthday? Birthday { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Birthday is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Birthday is not null)
        {
            Birthday.Write(writer);
        }
    }
}

public sealed class AccountCreateBusinessChatLinkFunc : ITLMethod<IBusinessChatLink>
{
    public uint ConstructorId => 0x8851e68eu;
    public IInputBusinessChatLink Link { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Link.Write(writer);
    }
}

public sealed class AccountEditBusinessChatLinkFunc : ITLMethod<IBusinessChatLink>
{
    public uint ConstructorId => 0x8c3410afu;
    public string Slug { get; set; } = string.Empty;
    public IInputBusinessChatLink Link { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
        Link.Write(writer);
    }
}

public sealed class AccountDeleteBusinessChatLinkFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x60073674u;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
    }
}

public sealed class AccountGetBusinessChatLinksFunc : ITLMethod<IAccountBusinessChatLinks>
{
    public uint ConstructorId => 0x6f70dde1u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountResolveBusinessChatLinkFunc : ITLMethod<IAccountResolvedBusinessChatLinks>
{
    public uint ConstructorId => 0x5492e5eeu;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
    }
}

public sealed class AccountUpdatePersonalChannelFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xd94305e0u;
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
    }
}

public sealed class AccountToggleSponsoredMessagesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb9d9a38du;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBool(Enabled);
    }
}

public sealed class AccountGetReactionsNotifySettingsFunc : ITLMethod<IReactionsNotifySettings>
{
    public uint ConstructorId => 0x06dd654cu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountSetReactionsNotifySettingsFunc : ITLMethod<IReactionsNotifySettings>
{
    public uint ConstructorId => 0x316ce548u;
    public IReactionsNotifySettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Settings.Write(writer);
    }
}

public sealed class AccountGetCollectibleEmojiStatusesFunc : ITLMethod<IAccountEmojiStatuses>
{
    public uint ConstructorId => 0x2e7b4543u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountGetPaidMessagesRevenueFunc : ITLMethod<IAccountPaidMessagesRevenue>
{
    public uint ConstructorId => 0x19ba4a67u;
    public IInputPeer? ParentPeer { get; set; }
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ParentPeer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (ParentPeer is not null)
        {
            ParentPeer.Write(writer);
        }
        UserId.Write(writer);
    }
}

public sealed class AccountToggleNoPaidMessagesExceptionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xfe2eda76u;
    public bool RefundCharged { get; set; }
    public bool RequirePayment { get; set; }
    public IInputPeer? ParentPeer { get; set; }
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (RefundCharged) flags |= 1 << 0;
        if (RequirePayment) flags |= 1 << 2;
        if (ParentPeer is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        if (ParentPeer is not null)
        {
            ParentPeer.Write(writer);
        }
        UserId.Write(writer);
    }
}

public sealed class AccountSetMainProfileTabFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x5dee78b0u;
    public IProfileTab Tab { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Tab.Write(writer);
    }
}

public sealed class AccountSaveMusicFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb26732a9u;
    public bool Unsave { get; set; }
    public IInputDocument Id { get; set; } = null!;
    public IInputDocument? AfterId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Unsave) flags |= 1 << 0;
        if (AfterId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Id.Write(writer);
        if (AfterId is not null)
        {
            AfterId.Write(writer);
        }
    }
}

public sealed class AccountGetSavedMusicIdsFunc : ITLMethod<IAccountSavedMusicIds>
{
    public uint ConstructorId => 0xe09d5fafu;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountGetUniqueGiftChatThemesFunc : ITLMethod<IAccountChatThemes>
{
    public uint ConstructorId => 0xe42ce9c9u;
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountInitPasskeyRegistrationFunc : ITLMethod<IAccountPasskeyRegistrationOptions>
{
    public uint ConstructorId => 0x429547e8u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountRegisterPasskeyFunc : ITLMethod<IPasskey>
{
    public uint ConstructorId => 0x55b41fd6u;
    public IInputPasskeyCredential Credential { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Credential.Write(writer);
    }
}

public sealed class AccountGetPasskeysFunc : ITLMethod<IAccountPasskeys>
{
    public uint ConstructorId => 0xea1f0c52u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountDeletePasskeyFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf5b5563fu;
    public string Id { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Id);
    }
}

public sealed class AccountConfirmBotConnectionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x67ed1f68u;
    public IInputUser BotId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        BotId.Write(writer);
    }
}

public sealed class AccountGetWebBrowserSettingsFunc : ITLMethod<IAccountWebBrowserSettings>
{
    public uint ConstructorId => 0x56655768u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AccountUpdateWebBrowserSettingsFunc : ITLMethod<IAccountWebBrowserSettings>
{
    public uint ConstructorId => 0x9adf82feu;
    public bool OpenExternalBrowser { get; set; }
    public bool DisplayCloseButton { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (OpenExternalBrowser) flags |= 1 << 0;
        if (DisplayCloseButton) flags |= 1 << 1;
        writer.WriteInt32(flags);
    }
}

public sealed class AccountToggleWebBrowserSettingsExceptionFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x60ed4229u;
    public bool Delete { get; set; }
    public bool? OpenExternalBrowser { get; set; }
    public string Url { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Delete) flags |= 1 << 1;
        if (OpenExternalBrowser is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (OpenExternalBrowser is not null)
        {
            writer.WriteBool(OpenExternalBrowser.Value);
        }
        writer.WriteString(Url);
    }
}

public sealed class AccountDeleteWebBrowserSettingsExceptionsFunc : ITLMethod<IAccountWebBrowserSettings>
{
    public uint ConstructorId => 0x86a0765du;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountReportSimBindDiagnosticsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x012573e2u;
    public List<IInputSimBindDiagnosticEvent> Events { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Events.Count);
        foreach (var item_0 in Events)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class AccountRequestSimBindFunc : ITLMethod<IAuthSentCode>
{
    public uint ConstructorId => 0x8fc93f87u;
    public ICodeSettings Settings { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Settings.Write(writer);
    }
}

public sealed class AccountConfirmSimBindFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x5a552844u;
    public string PhoneCodeHash { get; set; } = string.Empty;
    public string PhoneCode { get; set; } = string.Empty;
    public IInputSimInfo? Sim { get; set; }
    public IInputSimStatus? Status { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Sim is not null) flags |= 1 << 0;
        if (Status is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteString(PhoneCodeHash);
        writer.WriteString(PhoneCode);
        if (Sim is not null)
        {
            Sim.Write(writer);
        }
        if (Status is not null)
        {
            Status.Write(writer);
        }
    }
}

public sealed class AccountRequestSimBindOutboundFunc : ITLMethod<IAccountSimBindChallenge>
{
    public uint ConstructorId => 0xe4c9dedeu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountConfirmSimBindOutboundFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf5e5a683u;
    public string Token { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Token);
    }
}

public sealed class AccountGetSimBindStateFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x4e8a6aadu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountReportSimStatusFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x22875ffeu;
    public IInputSimStatus Status { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Status.Write(writer);
    }
}

public sealed class AccountRequestSimBindNativeFunc : ITLMethod<IAccountSimBindNonce>
{
    public uint ConstructorId => 0x508ffc04u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AccountConfirmSimBindNativeFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x7ae5536du;
    public string Nonce { get; set; } = string.Empty;
    public IInputSimStatus Status { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Nonce);
        Status.Write(writer);
    }
}

public sealed class AccountReportSimStateFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x03e968b8u;
    public bool SimPresent { get; set; }
    public bool SimChanged { get; set; }
    public IInputSimInfo? Sim { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (SimPresent) flags |= 1 << 0;
        if (SimChanged) flags |= 1 << 1;
        if (Sim is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        if (Sim is not null)
        {
            Sim.Write(writer);
        }
    }
}

public sealed class UsersGetUsersFunc : ITLMethod<List<IUser>>
{
    public uint ConstructorId => 0x0d91a548u;
    public List<IInputUser> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class UsersGetFullUserFunc : ITLMethod<IUsersUserFull>
{
    public uint ConstructorId => 0xb60f5918u;
    public IInputUser Id { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
    }
}

public sealed class UsersSetSecureValueErrorsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x90c894b5u;
    public IInputUser Id { get; set; } = null!;
    public List<ISecureValueError> Errors { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Errors.Count);
        foreach (var item_0 in Errors)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class UsersGetRequirementsToContactFunc : ITLMethod<List<IRequirementToContact>>
{
    public uint ConstructorId => 0xd89a83a3u;
    public List<IInputUser> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class UsersGetSavedMusicFunc : ITLMethod<IUsersSavedMusic>
{
    public uint ConstructorId => 0x788d7fe3u;
    public IInputUser Id { get; set; } = null!;
    public int Offset { get; set; }
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        writer.WriteInt32(Offset);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class UsersGetSavedMusicByIDFunc : ITLMethod<IUsersSavedMusic>
{
    public uint ConstructorId => 0x7573a4e9u;
    public IInputUser Id { get; set; } = null!;
    public List<IInputDocument> Documents { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Documents.Count);
        foreach (var item_0 in Documents)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class UsersSuggestBirthdayFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xfc533372u;
    public IInputUser Id { get; set; } = null!;
    public IBirthday Birthday { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        Birthday.Write(writer);
    }
}

public sealed class ContactsGetContactIDsFunc : ITLMethod<List<int>>
{
    public uint ConstructorId => 0x7adc669du;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class ContactsGetStatusesFunc : ITLMethod<List<IContactStatus>>
{
    public uint ConstructorId => 0xc4a353eeu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class ContactsGetContactsFunc : ITLMethod<IContactsContacts>
{
    public uint ConstructorId => 0x5dd69e12u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class ContactsImportContactsFunc : ITLMethod<IContactsImportedContacts>
{
    public uint ConstructorId => 0x2c800be5u;
    public List<IInputContact> Contacts { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Contacts.Count);
        foreach (var item_0 in Contacts)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class ContactsDeleteContactsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x096a0e00u;
    public List<IInputUser> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class ContactsDeleteByPhonesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1013fd9eu;
    public List<string> Phones { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Phones.Count);
        foreach (var item_0 in Phones)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class ContactsBlockFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x74cf44feu;
    public bool MyStoriesFrom { get; set; }
    public int? UntilDate { get; set; }
    public IInputPeer Id { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (MyStoriesFrom) flags |= 1 << 0;
        if (UntilDate is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        if (UntilDate is not null)
        {
            writer.WriteInt32(UntilDate.Value);
        }
        Id.Write(writer);
    }
}

public sealed class ContactsUnblockFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb550d328u;
    public bool MyStoriesFrom { get; set; }
    public IInputPeer Id { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (MyStoriesFrom) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Id.Write(writer);
    }
}

public sealed class ContactsGetBlockedFunc : ITLMethod<IContactsBlocked>
{
    public uint ConstructorId => 0x9a868f80u;
    public bool MyStoriesFrom { get; set; }
    public int Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (MyStoriesFrom) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt32(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class ContactsSearchFunc : ITLMethod<IContactsFound>
{
    public uint ConstructorId => 0x05f58d0fu;
    public bool Broadcasts { get; set; }
    public bool Bots { get; set; }
    public string Q { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Broadcasts) flags |= 1 << 0;
        if (Bots) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteString(Q);
        writer.WriteInt32(Limit);
    }
}

public sealed class ContactsResolveUsernameFunc : ITLMethod<IContactsResolvedPeer>
{
    public uint ConstructorId => 0x725afbbcu;
    public string Username { get; set; } = string.Empty;
    public string? Referer { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Referer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Username);
        if (Referer is not null)
        {
            writer.WriteString(Referer);
        }
    }
}

public sealed class ContactsGetTopPeersFunc : ITLMethod<IContactsTopPeers>
{
    public uint ConstructorId => 0x973478b6u;
    public bool Correspondents { get; set; }
    public bool BotsPm { get; set; }
    public bool BotsInline { get; set; }
    public bool PhoneCalls { get; set; }
    public bool ForwardUsers { get; set; }
    public bool ForwardChats { get; set; }
    public bool Groups { get; set; }
    public bool Channels { get; set; }
    public bool BotsApp { get; set; }
    public bool BotsGuestchat { get; set; }
    public int Offset { get; set; }
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Correspondents) flags |= 1 << 0;
        if (BotsPm) flags |= 1 << 1;
        if (BotsInline) flags |= 1 << 2;
        if (PhoneCalls) flags |= 1 << 3;
        if (ForwardUsers) flags |= 1 << 4;
        if (ForwardChats) flags |= 1 << 5;
        if (Groups) flags |= 1 << 10;
        if (Channels) flags |= 1 << 15;
        if (BotsApp) flags |= 1 << 16;
        if (BotsGuestchat) flags |= 1 << 17;
        writer.WriteInt32(flags);
        writer.WriteInt32(Offset);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class ContactsResetTopPeerRatingFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1ae373acu;
    public ITopPeerCategory Category { get; set; } = null!;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Category.Write(writer);
        Peer.Write(writer);
    }
}

public sealed class ContactsResetSavedFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x879537f1u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class ContactsGetSavedFunc : ITLMethod<List<ISavedContact>>
{
    public uint ConstructorId => 0x82f1e39fu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class ContactsToggleTopPeersFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8514bddau;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBool(Enabled);
    }
}

public sealed class ContactsAddContactFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd9ba2e54u;
    public bool AddPhonePrivacyException { get; set; }
    public IInputUser Id { get; set; } = null!;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public ITextWithEntities? Note { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (AddPhonePrivacyException) flags |= 1 << 0;
        if (Note is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Id.Write(writer);
        writer.WriteString(FirstName);
        writer.WriteString(LastName);
        writer.WriteString(Phone);
        if (Note is not null)
        {
            Note.Write(writer);
        }
    }
}

public sealed class ContactsAcceptContactFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf831a20fu;
    public IInputUser Id { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
    }
}

public sealed class ContactsGetLocatedFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd348bc44u;
    public bool Background { get; set; }
    public IInputGeoPoint GeoPoint { get; set; } = null!;
    public int? SelfExpires { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Background) flags |= 1 << 1;
        if (SelfExpires is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        GeoPoint.Write(writer);
        if (SelfExpires is not null)
        {
            writer.WriteInt32(SelfExpires.Value);
        }
    }
}

public sealed class ContactsBlockFromRepliesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x29a8962cu;
    public bool DeleteMessage { get; set; }
    public bool DeleteHistory { get; set; }
    public bool ReportSpam { get; set; }
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (DeleteMessage) flags |= 1 << 0;
        if (DeleteHistory) flags |= 1 << 1;
        if (ReportSpam) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteInt32(MsgId);
    }
}

public sealed class ContactsResolvePhoneFunc : ITLMethod<IContactsResolvedPeer>
{
    public uint ConstructorId => 0x8af94344u;
    public string Phone { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Phone);
    }
}

public sealed class ContactsExportContactTokenFunc : ITLMethod<IExportedContactToken>
{
    public uint ConstructorId => 0xf8654027u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class ContactsImportContactTokenFunc : ITLMethod<IUser>
{
    public uint ConstructorId => 0x13005788u;
    public string Token { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Token);
    }
}

public sealed class ContactsEditCloseFriendsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xba6705f0u;
    public List<long> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class ContactsSetBlockedFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x94c65c76u;
    public bool MyStoriesFrom { get; set; }
    public List<IInputPeer> Id { get; set; } = [];
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (MyStoriesFrom) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
        writer.WriteInt32(Limit);
    }
}

public sealed class ContactsGetBirthdaysFunc : ITLMethod<IContactsContactBirthdays>
{
    public uint ConstructorId => 0xdaeda864u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class ContactsGetSponsoredPeersFunc : ITLMethod<IContactsSponsoredPeers>
{
    public uint ConstructorId => 0xb6c8c393u;
    public string Q { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Q);
    }
}

public sealed class ContactsUpdateContactNoteFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x139f63fbu;
    public IInputUser Id { get; set; } = null!;
    public ITextWithEntities Note { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        Note.Write(writer);
    }
}

public sealed class ContactsExportNoPaidMessagesTokenFunc : ITLMethod<IExportedNoPaidMessagesToken>
{
    public uint ConstructorId => 0x83c586aeu;
    public bool Revoke { get; set; }
    public bool Temporary { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Revoke) flags |= 1 << 0;
        if (Temporary) flags |= 1 << 1;
        writer.WriteInt32(flags);
    }
}

public sealed class ContactsImportNoPaidMessagesTokenFunc : ITLMethod<IUser>
{
    public uint ConstructorId => 0x35a7c6cau;
    public IInputUser UserId { get; set; } = null!;
    public string Token { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        writer.WriteString(Token);
    }
}

public sealed class MessagesGetMessagesFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x63c66506u;
    public List<IInputMessage> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesGetDialogsFunc : ITLMethod<IMessagesDialogs>
{
    public uint ConstructorId => 0xa0f4cb4fu;
    public bool ExcludePinned { get; set; }
    public int? FolderId { get; set; }
    public int OffsetDate { get; set; }
    public int OffsetId { get; set; }
    public IInputPeer OffsetPeer { get; set; } = null!;
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ExcludePinned) flags |= 1 << 0;
        if (FolderId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        if (FolderId is not null)
        {
            writer.WriteInt32(FolderId.Value);
        }
        writer.WriteInt32(OffsetDate);
        writer.WriteInt32(OffsetId);
        OffsetPeer.Write(writer);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetHistoryFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x4423e6c5u;
    public IInputPeer Peer { get; set; } = null!;
    public int OffsetId { get; set; }
    public int OffsetDate { get; set; }
    public int AddOffset { get; set; }
    public int Limit { get; set; }
    public int MaxId { get; set; }
    public int MinId { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(OffsetDate);
        writer.WriteInt32(AddOffset);
        writer.WriteInt32(Limit);
        writer.WriteInt32(MaxId);
        writer.WriteInt32(MinId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesSearchFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x29ee847au;
    public IInputPeer Peer { get; set; } = null!;
    public string Q { get; set; } = string.Empty;
    public IInputPeer? FromId { get; set; }
    public IInputPeer? SavedPeerId { get; set; }
    public List<IReaction>? SavedReaction { get; set; }
    public int? TopMsgId { get; set; }
    public IMessagesFilter Filter { get; set; } = null!;
    public int MinDate { get; set; }
    public int MaxDate { get; set; }
    public int OffsetId { get; set; }
    public int AddOffset { get; set; }
    public int Limit { get; set; }
    public int MaxId { get; set; }
    public int MinId { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (FromId is not null) flags |= 1 << 0;
        if (SavedPeerId is not null) flags |= 1 << 2;
        if (SavedReaction is not null) flags |= 1 << 3;
        if (TopMsgId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(Q);
        if (FromId is not null)
        {
            FromId.Write(writer);
        }
        if (SavedPeerId is not null)
        {
            SavedPeerId.Write(writer);
        }
        if (SavedReaction is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(SavedReaction.Count);
            foreach (var item_0 in SavedReaction)
            {
                item_0.Write(writer);
            }
        }
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
        Filter.Write(writer);
        writer.WriteInt32(MinDate);
        writer.WriteInt32(MaxDate);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(AddOffset);
        writer.WriteInt32(Limit);
        writer.WriteInt32(MaxId);
        writer.WriteInt32(MinId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesReadHistoryFunc : ITLMethod<IMessagesAffectedMessages>
{
    public uint ConstructorId => 0x0e306d3au;
    public IInputPeer Peer { get; set; } = null!;
    public int MaxId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MaxId);
    }
}

public sealed class MessagesDeleteHistoryFunc : ITLMethod<IMessagesAffectedHistory>
{
    public uint ConstructorId => 0xb08f922au;
    public bool JustClear { get; set; }
    public bool Revoke { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int MaxId { get; set; }
    public int? MinDate { get; set; }
    public int? MaxDate { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (JustClear) flags |= 1 << 0;
        if (Revoke) flags |= 1 << 1;
        if (MinDate is not null) flags |= 1 << 2;
        if (MaxDate is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(MaxId);
        if (MinDate is not null)
        {
            writer.WriteInt32(MinDate.Value);
        }
        if (MaxDate is not null)
        {
            writer.WriteInt32(MaxDate.Value);
        }
    }
}

public sealed class MessagesDeleteMessagesFunc : ITLMethod<IMessagesAffectedMessages>
{
    public uint ConstructorId => 0xe58e95d2u;
    public bool Revoke { get; set; }
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Revoke) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesReceivedMessagesFunc : ITLMethod<List<IReceivedNotifyMessage>>
{
    public uint ConstructorId => 0x05a954c0u;
    public int MaxId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(MaxId);
    }
}

public sealed class MessagesSetTypingFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x58943ee2u;
    public IInputPeer Peer { get; set; } = null!;
    public int? TopMsgId { get; set; }
    public ISendMessageAction Action { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TopMsgId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
        Action.Write(writer);
    }
}

public sealed class MessagesSendMessageFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xfef48f62u;
    public bool NoWebpage { get; set; }
    public bool Silent { get; set; }
    public bool Background { get; set; }
    public bool ClearDraft { get; set; }
    public bool Noforwards { get; set; }
    public bool UpdateStickersetsOrder { get; set; }
    public bool InvertMedia { get; set; }
    public bool AllowPaidFloodskip { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputReplyTo? ReplyTo { get; set; }
    public string Message { get; set; } = string.Empty;
    public long RandomId { get; set; }
    public IReplyMarkup? ReplyMarkup { get; set; }
    public List<IMessageEntity>? Entities { get; set; }
    public int? ScheduleDate { get; set; }
    public int? ScheduleRepeatPeriod { get; set; }
    public IInputPeer? SendAs { get; set; }
    public IInputQuickReplyShortcut? QuickReplyShortcut { get; set; }
    public long? Effect { get; set; }
    public long? AllowPaidStars { get; set; }
    public ISuggestedPost? SuggestedPost { get; set; }
    public IInputRichMessage? RichMessage { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (NoWebpage) flags |= 1 << 1;
        if (Silent) flags |= 1 << 5;
        if (Background) flags |= 1 << 6;
        if (ClearDraft) flags |= 1 << 7;
        if (Noforwards) flags |= 1 << 14;
        if (UpdateStickersetsOrder) flags |= 1 << 15;
        if (InvertMedia) flags |= 1 << 16;
        if (AllowPaidFloodskip) flags |= 1 << 19;
        if (ReplyTo is not null) flags |= 1 << 0;
        if (ReplyMarkup is not null) flags |= 1 << 2;
        if (Entities is not null) flags |= 1 << 3;
        if (ScheduleDate is not null) flags |= 1 << 10;
        if (ScheduleRepeatPeriod is not null) flags |= 1 << 24;
        if (SendAs is not null) flags |= 1 << 13;
        if (QuickReplyShortcut is not null) flags |= 1 << 17;
        if (Effect is not null) flags |= 1 << 18;
        if (AllowPaidStars is not null) flags |= 1 << 21;
        if (SuggestedPost is not null) flags |= 1 << 22;
        if (RichMessage is not null) flags |= 1 << 23;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (ReplyTo is not null)
        {
            ReplyTo.Write(writer);
        }
        writer.WriteString(Message);
        writer.WriteInt64(RandomId);
        if (ReplyMarkup is not null)
        {
            ReplyMarkup.Write(writer);
        }
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        if (ScheduleDate is not null)
        {
            writer.WriteInt32(ScheduleDate.Value);
        }
        if (ScheduleRepeatPeriod is not null)
        {
            writer.WriteInt32(ScheduleRepeatPeriod.Value);
        }
        if (SendAs is not null)
        {
            SendAs.Write(writer);
        }
        if (QuickReplyShortcut is not null)
        {
            QuickReplyShortcut.Write(writer);
        }
        if (Effect is not null)
        {
            writer.WriteInt64(Effect.Value);
        }
        if (AllowPaidStars is not null)
        {
            writer.WriteInt64(AllowPaidStars.Value);
        }
        if (SuggestedPost is not null)
        {
            SuggestedPost.Write(writer);
        }
        if (RichMessage is not null)
        {
            RichMessage.Write(writer);
        }
    }
}

public sealed class MessagesSendMediaFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x57af76cau;
    public bool Silent { get; set; }
    public bool Background { get; set; }
    public bool ClearDraft { get; set; }
    public bool Noforwards { get; set; }
    public bool UpdateStickersetsOrder { get; set; }
    public bool InvertMedia { get; set; }
    public bool AllowPaidFloodskip { get; set; }
    public bool Transcribed { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputReplyTo? ReplyTo { get; set; }
    public IInputMedia Media { get; set; } = null!;
    public string Message { get; set; } = string.Empty;
    public List<ITranscriptionTimestamp>? TranscriptionTimestamps { get; set; }
    public long RandomId { get; set; }
    public IReplyMarkup? ReplyMarkup { get; set; }
    public List<IMessageEntity>? Entities { get; set; }
    public int? ScheduleDate { get; set; }
    public int? ScheduleRepeatPeriod { get; set; }
    public IInputPeer? SendAs { get; set; }
    public IInputQuickReplyShortcut? QuickReplyShortcut { get; set; }
    public long? Effect { get; set; }
    public long? AllowPaidStars { get; set; }
    public ISuggestedPost? SuggestedPost { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Silent) flags |= 1 << 5;
        if (Background) flags |= 1 << 6;
        if (ClearDraft) flags |= 1 << 7;
        if (Noforwards) flags |= 1 << 14;
        if (UpdateStickersetsOrder) flags |= 1 << 15;
        if (InvertMedia) flags |= 1 << 16;
        if (AllowPaidFloodskip) flags |= 1 << 19;
        if (Transcribed) flags |= 1 << 25;
        if (ReplyTo is not null) flags |= 1 << 0;
        if (TranscriptionTimestamps is not null) flags |= 1 << 26;
        if (ReplyMarkup is not null) flags |= 1 << 2;
        if (Entities is not null) flags |= 1 << 3;
        if (ScheduleDate is not null) flags |= 1 << 10;
        if (ScheduleRepeatPeriod is not null) flags |= 1 << 24;
        if (SendAs is not null) flags |= 1 << 13;
        if (QuickReplyShortcut is not null) flags |= 1 << 17;
        if (Effect is not null) flags |= 1 << 18;
        if (AllowPaidStars is not null) flags |= 1 << 21;
        if (SuggestedPost is not null) flags |= 1 << 22;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (ReplyTo is not null)
        {
            ReplyTo.Write(writer);
        }
        Media.Write(writer);
        writer.WriteString(Message);
        if (TranscriptionTimestamps is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(TranscriptionTimestamps.Count);
            foreach (var item_0 in TranscriptionTimestamps)
            {
                item_0.Write(writer);
            }
        }
        writer.WriteInt64(RandomId);
        if (ReplyMarkup is not null)
        {
            ReplyMarkup.Write(writer);
        }
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        if (ScheduleDate is not null)
        {
            writer.WriteInt32(ScheduleDate.Value);
        }
        if (ScheduleRepeatPeriod is not null)
        {
            writer.WriteInt32(ScheduleRepeatPeriod.Value);
        }
        if (SendAs is not null)
        {
            SendAs.Write(writer);
        }
        if (QuickReplyShortcut is not null)
        {
            QuickReplyShortcut.Write(writer);
        }
        if (Effect is not null)
        {
            writer.WriteInt64(Effect.Value);
        }
        if (AllowPaidStars is not null)
        {
            writer.WriteInt64(AllowPaidStars.Value);
        }
        if (SuggestedPost is not null)
        {
            SuggestedPost.Write(writer);
        }
    }
}

public sealed class MessagesForwardMessagesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x13704a7cu;
    public bool Silent { get; set; }
    public bool Background { get; set; }
    public bool WithMyScore { get; set; }
    public bool DropAuthor { get; set; }
    public bool DropMediaCaptions { get; set; }
    public bool Noforwards { get; set; }
    public bool AllowPaidFloodskip { get; set; }
    public bool FromEphemeral { get; set; }
    public IInputPeer FromPeer { get; set; } = null!;
    public List<int> Id { get; set; } = [];
    public List<long> RandomId { get; set; } = [];
    public IInputPeer ToPeer { get; set; } = null!;
    public int? TopMsgId { get; set; }
    public IInputReplyTo? ReplyTo { get; set; }
    public int? ScheduleDate { get; set; }
    public int? ScheduleRepeatPeriod { get; set; }
    public IInputPeer? SendAs { get; set; }
    public IInputQuickReplyShortcut? QuickReplyShortcut { get; set; }
    public long? Effect { get; set; }
    public int? VideoTimestamp { get; set; }
    public long? AllowPaidStars { get; set; }
    public ISuggestedPost? SuggestedPost { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Silent) flags |= 1 << 5;
        if (Background) flags |= 1 << 6;
        if (WithMyScore) flags |= 1 << 8;
        if (DropAuthor) flags |= 1 << 11;
        if (DropMediaCaptions) flags |= 1 << 12;
        if (Noforwards) flags |= 1 << 14;
        if (AllowPaidFloodskip) flags |= 1 << 19;
        if (FromEphemeral) flags |= 1 << 25;
        if (TopMsgId is not null) flags |= 1 << 9;
        if (ReplyTo is not null) flags |= 1 << 22;
        if (ScheduleDate is not null) flags |= 1 << 10;
        if (ScheduleRepeatPeriod is not null) flags |= 1 << 24;
        if (SendAs is not null) flags |= 1 << 13;
        if (QuickReplyShortcut is not null) flags |= 1 << 17;
        if (Effect is not null) flags |= 1 << 18;
        if (VideoTimestamp is not null) flags |= 1 << 20;
        if (AllowPaidStars is not null) flags |= 1 << 21;
        if (SuggestedPost is not null) flags |= 1 << 23;
        writer.WriteInt32(flags);
        FromPeer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(RandomId.Count);
        foreach (var item_0 in RandomId)
        {
            writer.WriteInt64(item_0);
        }
        ToPeer.Write(writer);
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
        if (ReplyTo is not null)
        {
            ReplyTo.Write(writer);
        }
        if (ScheduleDate is not null)
        {
            writer.WriteInt32(ScheduleDate.Value);
        }
        if (ScheduleRepeatPeriod is not null)
        {
            writer.WriteInt32(ScheduleRepeatPeriod.Value);
        }
        if (SendAs is not null)
        {
            SendAs.Write(writer);
        }
        if (QuickReplyShortcut is not null)
        {
            QuickReplyShortcut.Write(writer);
        }
        if (Effect is not null)
        {
            writer.WriteInt64(Effect.Value);
        }
        if (VideoTimestamp is not null)
        {
            writer.WriteInt32(VideoTimestamp.Value);
        }
        if (AllowPaidStars is not null)
        {
            writer.WriteInt64(AllowPaidStars.Value);
        }
        if (SuggestedPost is not null)
        {
            SuggestedPost.Write(writer);
        }
    }
}

public sealed class MessagesReportSpamFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xcf1592dbu;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class MessagesGetPeerSettingsFunc : ITLMethod<IMessagesPeerSettings>
{
    public uint ConstructorId => 0xefd9a6a2u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class MessagesReportFunc : ITLMethod<IReportResult>
{
    public uint ConstructorId => 0xfc78af9bu;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];
    public byte[] Option { get; set; } = [];
    public string Message { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
        writer.WriteBytes(Option);
        writer.WriteString(Message);
    }
}

public sealed class MessagesGetChatsFunc : ITLMethod<IMessagesChats>
{
    public uint ConstructorId => 0x49e9528fu;
    public List<long> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class MessagesGetFullChatFunc : ITLMethod<IMessagesChatFull>
{
    public uint ConstructorId => 0xaeb00b34u;
    public long ChatId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ChatId);
    }
}

public sealed class MessagesEditChatTitleFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x73783ffdu;
    public long ChatId { get; set; }
    public string Title { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ChatId);
        writer.WriteString(Title);
    }
}

public sealed class MessagesEditChatPhotoFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x35ddd674u;
    public long ChatId { get; set; }
    public IInputChatPhoto Photo { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ChatId);
        Photo.Write(writer);
    }
}

public sealed class MessagesAddChatUserFunc : ITLMethod<IMessagesInvitedUsers>
{
    public uint ConstructorId => 0xcbc6d107u;
    public long ChatId { get; set; }
    public IInputUser UserId { get; set; } = null!;
    public int FwdLimit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ChatId);
        UserId.Write(writer);
        writer.WriteInt32(FwdLimit);
    }
}

public sealed class MessagesDeleteChatUserFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xa2185cabu;
    public bool RevokeHistory { get; set; }
    public long ChatId { get; set; }
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (RevokeHistory) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(ChatId);
        UserId.Write(writer);
    }
}

public sealed class MessagesCreateChatFunc : ITLMethod<IMessagesInvitedUsers>
{
    public uint ConstructorId => 0x92ceddd4u;
    public List<IInputUser> Users { get; set; } = [];
    public string Title { get; set; } = string.Empty;
    public int? TtlPeriod { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TtlPeriod is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Users.Count);
        foreach (var item_0 in Users)
        {
            item_0.Write(writer);
        }
        writer.WriteString(Title);
        if (TtlPeriod is not null)
        {
            writer.WriteInt32(TtlPeriod.Value);
        }
    }
}

public sealed class MessagesGetDhConfigFunc : ITLMethod<IMessagesDhConfig>
{
    public uint ConstructorId => 0x26cf8950u;
    public int Version { get; set; }
    public int RandomLength { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Version);
        writer.WriteInt32(RandomLength);
    }
}

public sealed class MessagesRequestEncryptionFunc : ITLMethod<IEncryptedChat>
{
    public uint ConstructorId => 0xf64daf43u;
    public IInputUser UserId { get; set; } = null!;
    public int RandomId { get; set; }
    public byte[] GA { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        writer.WriteInt32(RandomId);
        writer.WriteBytes(GA);
    }
}

public sealed class MessagesAcceptEncryptionFunc : ITLMethod<IEncryptedChat>
{
    public uint ConstructorId => 0x3dbc0415u;
    public IInputEncryptedChat Peer { get; set; } = null!;
    public byte[] GB { get; set; } = [];
    public long KeyFingerprint { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBytes(GB);
        writer.WriteInt64(KeyFingerprint);
    }
}

public sealed class MessagesDiscardEncryptionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf393aea0u;
    public bool DeleteHistory { get; set; }
    public int ChatId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (DeleteHistory) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt32(ChatId);
    }
}

public sealed class MessagesSetEncryptedTypingFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x791451edu;
    public IInputEncryptedChat Peer { get; set; } = null!;
    public bool Typing { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBool(Typing);
    }
}

public sealed class MessagesReadEncryptedHistoryFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x7f4b690au;
    public IInputEncryptedChat Peer { get; set; } = null!;
    public int MaxDate { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MaxDate);
    }
}

public sealed class MessagesSendEncryptedFunc : ITLMethod<IMessagesSentEncryptedMessage>
{
    public uint ConstructorId => 0x44fa7a15u;
    public bool Silent { get; set; }
    public IInputEncryptedChat Peer { get; set; } = null!;
    public long RandomId { get; set; }
    public byte[] Data { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Silent) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt64(RandomId);
        writer.WriteBytes(Data);
    }
}

public sealed class MessagesSendEncryptedFileFunc : ITLMethod<IMessagesSentEncryptedMessage>
{
    public uint ConstructorId => 0x5559481du;
    public bool Silent { get; set; }
    public IInputEncryptedChat Peer { get; set; } = null!;
    public long RandomId { get; set; }
    public byte[] Data { get; set; } = [];
    public IInputEncryptedFile File { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Silent) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt64(RandomId);
        writer.WriteBytes(Data);
        File.Write(writer);
    }
}

public sealed class MessagesSendEncryptedServiceFunc : ITLMethod<IMessagesSentEncryptedMessage>
{
    public uint ConstructorId => 0x32d439a4u;
    public IInputEncryptedChat Peer { get; set; } = null!;
    public long RandomId { get; set; }
    public byte[] Data { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt64(RandomId);
        writer.WriteBytes(Data);
    }
}

public sealed class MessagesReceivedQueueFunc : ITLMethod<List<long>>
{
    public uint ConstructorId => 0x55a5bb66u;
    public int MaxQts { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(MaxQts);
    }
}

public sealed class MessagesReportEncryptedSpamFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4b0c8c0fu;
    public IInputEncryptedChat Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class MessagesReadMessageContentsFunc : ITLMethod<IMessagesAffectedMessages>
{
    public uint ConstructorId => 0x36a73f77u;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesGetStickersFunc : ITLMethod<IMessagesStickers>
{
    public uint ConstructorId => 0xd5a5d3a1u;
    public string Emoticon { get; set; } = string.Empty;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Emoticon);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetAllStickersFunc : ITLMethod<IMessagesAllStickers>
{
    public uint ConstructorId => 0xb8a0a1a8u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetWebPagePreviewFunc : ITLMethod<IMessagesWebPagePreview>
{
    public uint ConstructorId => 0x570d6f6fu;
    public string Message { get; set; } = string.Empty;
    public List<IMessageEntity>? Entities { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Entities is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        writer.WriteString(Message);
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
    }
}

public sealed class MessagesExportChatInviteFunc : ITLMethod<IExportedChatInvite>
{
    public uint ConstructorId => 0xa455de90u;
    public bool LegacyRevokePermanent { get; set; }
    public bool RequestNeeded { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int? ExpireDate { get; set; }
    public int? UsageLimit { get; set; }
    public string? Title { get; set; }
    public IStarsSubscriptionPricing? SubscriptionPricing { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (LegacyRevokePermanent) flags |= 1 << 2;
        if (RequestNeeded) flags |= 1 << 3;
        if (ExpireDate is not null) flags |= 1 << 0;
        if (UsageLimit is not null) flags |= 1 << 1;
        if (Title is not null) flags |= 1 << 4;
        if (SubscriptionPricing is not null) flags |= 1 << 5;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (ExpireDate is not null)
        {
            writer.WriteInt32(ExpireDate.Value);
        }
        if (UsageLimit is not null)
        {
            writer.WriteInt32(UsageLimit.Value);
        }
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
        if (SubscriptionPricing is not null)
        {
            SubscriptionPricing.Write(writer);
        }
    }
}

public sealed class MessagesCheckChatInviteFunc : ITLMethod<IChatInvite>
{
    public uint ConstructorId => 0x3eadb1bbu;
    public string Hash { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Hash);
    }
}

public sealed class MessagesImportChatInviteFunc : ITLMethod<IMessagesChatInviteJoinResult>
{
    public uint ConstructorId => 0xde91436eu;
    public string Hash { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Hash);
    }
}

public sealed class MessagesGetStickerSetFunc : ITLMethod<IMessagesStickerSet>
{
    public uint ConstructorId => 0xc8a0ec74u;
    public IInputStickerSet Stickerset { get; set; } = null!;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stickerset.Write(writer);
        writer.WriteInt32(Hash);
    }
}

public sealed class MessagesInstallStickerSetFunc : ITLMethod<IMessagesStickerSetInstallResult>
{
    public uint ConstructorId => 0xc78fe460u;
    public IInputStickerSet Stickerset { get; set; } = null!;
    public bool Archived { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stickerset.Write(writer);
        writer.WriteBool(Archived);
    }
}

public sealed class MessagesUninstallStickerSetFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf96e55deu;
    public IInputStickerSet Stickerset { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stickerset.Write(writer);
    }
}

public sealed class MessagesStartBotFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xe6df7378u;
    public IInputUser Bot { get; set; } = null!;
    public IInputPeer Peer { get; set; } = null!;
    public long RandomId { get; set; }
    public string StartParam { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        Peer.Write(writer);
        writer.WriteInt64(RandomId);
        writer.WriteString(StartParam);
    }
}

public sealed class MessagesGetMessagesViewsFunc : ITLMethod<IMessagesMessageViews>
{
    public uint ConstructorId => 0x5784d3e1u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];
    public bool Increment { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
        writer.WriteBool(Increment);
    }
}

public sealed class MessagesEditChatAdminFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xa85bd1c2u;
    public long ChatId { get; set; }
    public IInputUser UserId { get; set; } = null!;
    public bool IsAdmin { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ChatId);
        UserId.Write(writer);
        writer.WriteBool(IsAdmin);
    }
}

public sealed class MessagesMigrateChatFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xa2875319u;
    public long ChatId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ChatId);
    }
}

public sealed class MessagesSearchGlobalFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x6126a43cu;
    public bool BroadcastsOnly { get; set; }
    public bool GroupsOnly { get; set; }
    public bool UsersOnly { get; set; }
    public int? FolderId { get; set; }
    public IInputChannel? Community { get; set; }
    public string Q { get; set; } = string.Empty;
    public IMessagesFilter Filter { get; set; } = null!;
    public int MinDate { get; set; }
    public int MaxDate { get; set; }
    public int OffsetRate { get; set; }
    public IInputPeer OffsetPeer { get; set; } = null!;
    public int OffsetId { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (BroadcastsOnly) flags |= 1 << 1;
        if (GroupsOnly) flags |= 1 << 2;
        if (UsersOnly) flags |= 1 << 3;
        if (FolderId is not null) flags |= 1 << 0;
        if (Community is not null) flags |= 1 << 4;
        writer.WriteInt32(flags);
        if (FolderId is not null)
        {
            writer.WriteInt32(FolderId.Value);
        }
        if (Community is not null)
        {
            Community.Write(writer);
        }
        writer.WriteString(Q);
        Filter.Write(writer);
        writer.WriteInt32(MinDate);
        writer.WriteInt32(MaxDate);
        writer.WriteInt32(OffsetRate);
        OffsetPeer.Write(writer);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesReorderStickerSetsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x78337739u;
    public bool Masks { get; set; }
    public bool Emojis { get; set; }
    public List<long> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Masks) flags |= 1 << 0;
        if (Emojis) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class MessagesGetDocumentByHashFunc : ITLMethod<IDocument>
{
    public uint ConstructorId => 0xb1f2061fu;
    public byte[] Sha256 { get; set; } = [];
    public long Size { get; set; }
    public string MimeType { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBytes(Sha256);
        writer.WriteInt64(Size);
        writer.WriteString(MimeType);
    }
}

public sealed class MessagesGetSavedGifsFunc : ITLMethod<IMessagesSavedGifs>
{
    public uint ConstructorId => 0x5cf09635u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesSaveGifFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x327a30cbu;
    public IInputDocument Id { get; set; } = null!;
    public bool Unsave { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        writer.WriteBool(Unsave);
    }
}

public sealed class MessagesGetInlineBotResultsFunc : ITLMethod<IMessagesBotResults>
{
    public uint ConstructorId => 0x514e999du;
    public IInputUser Bot { get; set; } = null!;
    public IInputPeer Peer { get; set; } = null!;
    public IInputGeoPoint? GeoPoint { get; set; }
    public string Query { get; set; } = string.Empty;
    public string Offset { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (GeoPoint is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Bot.Write(writer);
        Peer.Write(writer);
        if (GeoPoint is not null)
        {
            GeoPoint.Write(writer);
        }
        writer.WriteString(Query);
        writer.WriteString(Offset);
    }
}

public sealed class MessagesSetInlineBotResultsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xbb12a419u;
    public bool Gallery { get; set; }
    public bool Private { get; set; }
    public long QueryId { get; set; }
    public List<IInputBotInlineResult> Results { get; set; } = [];
    public int CacheTime { get; set; }
    public string? NextOffset { get; set; }
    public IInlineBotSwitchPM? SwitchPm { get; set; }
    public IInlineBotWebView? SwitchWebview { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Gallery) flags |= 1 << 0;
        if (Private) flags |= 1 << 1;
        if (NextOffset is not null) flags |= 1 << 2;
        if (SwitchPm is not null) flags |= 1 << 3;
        if (SwitchWebview is not null) flags |= 1 << 4;
        writer.WriteInt32(flags);
        writer.WriteInt64(QueryId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Results.Count);
        foreach (var item_0 in Results)
        {
            item_0.Write(writer);
        }
        writer.WriteInt32(CacheTime);
        if (NextOffset is not null)
        {
            writer.WriteString(NextOffset);
        }
        if (SwitchPm is not null)
        {
            SwitchPm.Write(writer);
        }
        if (SwitchWebview is not null)
        {
            SwitchWebview.Write(writer);
        }
    }
}

public sealed class MessagesSendInlineBotResultFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xc0cf7646u;
    public bool Silent { get; set; }
    public bool Background { get; set; }
    public bool ClearDraft { get; set; }
    public bool HideVia { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputReplyTo? ReplyTo { get; set; }
    public long RandomId { get; set; }
    public long QueryId { get; set; }
    public string Id { get; set; } = string.Empty;
    public int? ScheduleDate { get; set; }
    public IInputPeer? SendAs { get; set; }
    public IInputQuickReplyShortcut? QuickReplyShortcut { get; set; }
    public long? AllowPaidStars { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Silent) flags |= 1 << 5;
        if (Background) flags |= 1 << 6;
        if (ClearDraft) flags |= 1 << 7;
        if (HideVia) flags |= 1 << 11;
        if (ReplyTo is not null) flags |= 1 << 0;
        if (ScheduleDate is not null) flags |= 1 << 10;
        if (SendAs is not null) flags |= 1 << 13;
        if (QuickReplyShortcut is not null) flags |= 1 << 17;
        if (AllowPaidStars is not null) flags |= 1 << 21;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (ReplyTo is not null)
        {
            ReplyTo.Write(writer);
        }
        writer.WriteInt64(RandomId);
        writer.WriteInt64(QueryId);
        writer.WriteString(Id);
        if (ScheduleDate is not null)
        {
            writer.WriteInt32(ScheduleDate.Value);
        }
        if (SendAs is not null)
        {
            SendAs.Write(writer);
        }
        if (QuickReplyShortcut is not null)
        {
            QuickReplyShortcut.Write(writer);
        }
        if (AllowPaidStars is not null)
        {
            writer.WriteInt64(AllowPaidStars.Value);
        }
    }
}

public sealed class MessagesGetMessageEditDataFunc : ITLMethod<IMessagesMessageEditData>
{
    public uint ConstructorId => 0xfda68d36u;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Id);
    }
}

public sealed class MessagesEditMessageFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x56a3cbbdu;
    public bool NoWebpage { get; set; }
    public bool InvertMedia { get; set; }
    public bool Transcribed { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public string? Message { get; set; }
    public List<ITranscriptionTimestamp>? TranscriptionTimestamps { get; set; }
    public IInputMedia? Media { get; set; }
    public IReplyMarkup? ReplyMarkup { get; set; }
    public List<IMessageEntity>? Entities { get; set; }
    public int? ScheduleDate { get; set; }
    public int? ScheduleRepeatPeriod { get; set; }
    public int? QuickReplyShortcutId { get; set; }
    public IInputRichMessage? RichMessage { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (NoWebpage) flags |= 1 << 1;
        if (InvertMedia) flags |= 1 << 16;
        if (Transcribed) flags |= 1 << 24;
        if (Message is not null) flags |= 1 << 11;
        if (TranscriptionTimestamps is not null) flags |= 1 << 25;
        if (Media is not null) flags |= 1 << 14;
        if (ReplyMarkup is not null) flags |= 1 << 2;
        if (Entities is not null) flags |= 1 << 3;
        if (ScheduleDate is not null) flags |= 1 << 15;
        if (ScheduleRepeatPeriod is not null) flags |= 1 << 18;
        if (QuickReplyShortcutId is not null) flags |= 1 << 17;
        if (RichMessage is not null) flags |= 1 << 23;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        if (Message is not null)
        {
            writer.WriteString(Message);
        }
        if (TranscriptionTimestamps is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(TranscriptionTimestamps.Count);
            foreach (var item_0 in TranscriptionTimestamps)
            {
                item_0.Write(writer);
            }
        }
        if (Media is not null)
        {
            Media.Write(writer);
        }
        if (ReplyMarkup is not null)
        {
            ReplyMarkup.Write(writer);
        }
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        if (ScheduleDate is not null)
        {
            writer.WriteInt32(ScheduleDate.Value);
        }
        if (ScheduleRepeatPeriod is not null)
        {
            writer.WriteInt32(ScheduleRepeatPeriod.Value);
        }
        if (QuickReplyShortcutId is not null)
        {
            writer.WriteInt32(QuickReplyShortcutId.Value);
        }
        if (RichMessage is not null)
        {
            RichMessage.Write(writer);
        }
    }
}

public sealed class MessagesEditInlineBotMessageFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x33908b3eu;
    public bool NoWebpage { get; set; }
    public bool InvertMedia { get; set; }
    public bool Transcribed { get; set; }
    public IInputBotInlineMessageID Id { get; set; } = null!;
    public string? Message { get; set; }
    public List<ITranscriptionTimestamp>? TranscriptionTimestamps { get; set; }
    public IInputMedia? Media { get; set; }
    public IReplyMarkup? ReplyMarkup { get; set; }
    public List<IMessageEntity>? Entities { get; set; }
    public IInputRichMessage? RichMessage { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (NoWebpage) flags |= 1 << 1;
        if (InvertMedia) flags |= 1 << 16;
        if (Transcribed) flags |= 1 << 24;
        if (Message is not null) flags |= 1 << 11;
        if (TranscriptionTimestamps is not null) flags |= 1 << 25;
        if (Media is not null) flags |= 1 << 14;
        if (ReplyMarkup is not null) flags |= 1 << 2;
        if (Entities is not null) flags |= 1 << 3;
        if (RichMessage is not null) flags |= 1 << 23;
        writer.WriteInt32(flags);
        Id.Write(writer);
        if (Message is not null)
        {
            writer.WriteString(Message);
        }
        if (TranscriptionTimestamps is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(TranscriptionTimestamps.Count);
            foreach (var item_0 in TranscriptionTimestamps)
            {
                item_0.Write(writer);
            }
        }
        if (Media is not null)
        {
            Media.Write(writer);
        }
        if (ReplyMarkup is not null)
        {
            ReplyMarkup.Write(writer);
        }
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        if (RichMessage is not null)
        {
            RichMessage.Write(writer);
        }
    }
}

public sealed class MessagesGetBotCallbackAnswerFunc : ITLMethod<IMessagesBotCallbackAnswer>
{
    public uint ConstructorId => 0x9342ca07u;
    public bool Game { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public byte[]? Data { get; set; }
    public IInputCheckPasswordSRP? Password { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Game) flags |= 1 << 1;
        if (Data is not null) flags |= 1 << 0;
        if (Password is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        if (Data is not null)
        {
            writer.WriteBytes(Data);
        }
        if (Password is not null)
        {
            Password.Write(writer);
        }
    }
}

public sealed class MessagesSetBotCallbackAnswerFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xd58f130au;
    public bool Alert { get; set; }
    public long QueryId { get; set; }
    public string? Message { get; set; }
    public string? Url { get; set; }
    public int CacheTime { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Alert) flags |= 1 << 1;
        if (Message is not null) flags |= 1 << 0;
        if (Url is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteInt64(QueryId);
        if (Message is not null)
        {
            writer.WriteString(Message);
        }
        if (Url is not null)
        {
            writer.WriteString(Url);
        }
        writer.WriteInt32(CacheTime);
    }
}

public sealed class MessagesGetPeerDialogsFunc : ITLMethod<IMessagesPeerDialogs>
{
    public uint ConstructorId => 0xe470bcfdu;
    public List<IInputDialogPeer> Peers { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Peers.Count);
        foreach (var item_0 in Peers)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesSaveDraftFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xad0fa15cu;
    public bool NoWebpage { get; set; }
    public bool InvertMedia { get; set; }
    public IInputReplyTo? ReplyTo { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string Message { get; set; } = string.Empty;
    public List<IMessageEntity>? Entities { get; set; }
    public IInputMedia? Media { get; set; }
    public long? Effect { get; set; }
    public ISuggestedPost? SuggestedPost { get; set; }
    public IInputRichMessage? RichMessage { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (NoWebpage) flags |= 1 << 1;
        if (InvertMedia) flags |= 1 << 6;
        if (ReplyTo is not null) flags |= 1 << 4;
        if (Entities is not null) flags |= 1 << 3;
        if (Media is not null) flags |= 1 << 5;
        if (Effect is not null) flags |= 1 << 7;
        if (SuggestedPost is not null) flags |= 1 << 8;
        if (RichMessage is not null) flags |= 1 << 9;
        writer.WriteInt32(flags);
        if (ReplyTo is not null)
        {
            ReplyTo.Write(writer);
        }
        Peer.Write(writer);
        writer.WriteString(Message);
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        if (Media is not null)
        {
            Media.Write(writer);
        }
        if (Effect is not null)
        {
            writer.WriteInt64(Effect.Value);
        }
        if (SuggestedPost is not null)
        {
            SuggestedPost.Write(writer);
        }
        if (RichMessage is not null)
        {
            RichMessage.Write(writer);
        }
    }
}

public sealed class MessagesGetAllDraftsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x6a3f8d65u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesGetFeaturedStickersFunc : ITLMethod<IMessagesFeaturedStickers>
{
    public uint ConstructorId => 0x64780b14u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesReadFeaturedStickersFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x5b118126u;
    public List<long> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class MessagesGetRecentStickersFunc : ITLMethod<IMessagesRecentStickers>
{
    public uint ConstructorId => 0x9da9403bu;
    public bool Attached { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Attached) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesSaveRecentStickerFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x392718f8u;
    public bool Attached { get; set; }
    public IInputDocument Id { get; set; } = null!;
    public bool Unsave { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Attached) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Id.Write(writer);
        writer.WriteBool(Unsave);
    }
}

public sealed class MessagesClearRecentStickersFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8999602du;
    public bool Attached { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Attached) flags |= 1 << 0;
        writer.WriteInt32(flags);
    }
}

public sealed class MessagesGetArchivedStickersFunc : ITLMethod<IMessagesArchivedStickers>
{
    public uint ConstructorId => 0x57f17692u;
    public bool Masks { get; set; }
    public bool Emojis { get; set; }
    public long OffsetId { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Masks) flags |= 1 << 0;
        if (Emojis) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteInt64(OffsetId);
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesGetMaskStickersFunc : ITLMethod<IMessagesAllStickers>
{
    public uint ConstructorId => 0x640f82b8u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetAttachedStickersFunc : ITLMethod<List<IStickerSetCovered>>
{
    public uint ConstructorId => 0xcc5b67ccu;
    public IInputStickeredMedia Media { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Media.Write(writer);
    }
}

public sealed class MessagesSetGameScoreFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x8ef8ecc0u;
    public bool EditMessage { get; set; }
    public bool Force { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public IInputUser UserId { get; set; } = null!;
    public int Score { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (EditMessage) flags |= 1 << 0;
        if (Force) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        UserId.Write(writer);
        writer.WriteInt32(Score);
    }
}

public sealed class MessagesSetInlineGameScoreFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x15ad9f64u;
    public bool EditMessage { get; set; }
    public bool Force { get; set; }
    public IInputBotInlineMessageID Id { get; set; } = null!;
    public IInputUser UserId { get; set; } = null!;
    public int Score { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (EditMessage) flags |= 1 << 0;
        if (Force) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Id.Write(writer);
        UserId.Write(writer);
        writer.WriteInt32(Score);
    }
}

public sealed class MessagesGetGameHighScoresFunc : ITLMethod<IMessagesHighScores>
{
    public uint ConstructorId => 0xe822649du;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        UserId.Write(writer);
    }
}

public sealed class MessagesGetInlineGameHighScoresFunc : ITLMethod<IMessagesHighScores>
{
    public uint ConstructorId => 0x0f635e1bu;
    public IInputBotInlineMessageID Id { get; set; } = null!;
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        UserId.Write(writer);
    }
}

public sealed class MessagesGetCommonChatsFunc : ITLMethod<IMessagesChats>
{
    public uint ConstructorId => 0xe40ca104u;
    public IInputUser UserId { get; set; } = null!;
    public long MaxId { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        writer.WriteInt64(MaxId);
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesGetWebPageFunc : ITLMethod<IMessagesWebPage>
{
    public uint ConstructorId => 0x8d9692a3u;
    public string Url { get; set; } = string.Empty;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Url);
        writer.WriteInt32(Hash);
    }
}

public sealed class MessagesToggleDialogPinFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xa731e257u;
    public bool Pinned { get; set; }
    public IInputDialogPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Pinned) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
    }
}

public sealed class MessagesReorderPinnedDialogsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x3b1adf37u;
    public bool Force { get; set; }
    public int FolderId { get; set; }
    public List<IInputDialogPeer> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Force) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt32(FolderId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesGetPinnedDialogsFunc : ITLMethod<IMessagesPeerDialogs>
{
    public uint ConstructorId => 0xd6b94df2u;
    public int FolderId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(FolderId);
    }
}

public sealed class MessagesSetBotShippingResultsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xe5f672fau;
    public long QueryId { get; set; }
    public string? Error { get; set; }
    public List<IShippingOption>? ShippingOptions { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Error is not null) flags |= 1 << 0;
        if (ShippingOptions is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteInt64(QueryId);
        if (Error is not null)
        {
            writer.WriteString(Error);
        }
        if (ShippingOptions is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(ShippingOptions.Count);
            foreach (var item_0 in ShippingOptions)
            {
                item_0.Write(writer);
            }
        }
    }
}

public sealed class MessagesSetBotPrecheckoutResultsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x09c2dd95u;
    public bool Success { get; set; }
    public long QueryId { get; set; }
    public string? Error { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Success) flags |= 1 << 1;
        if (Error is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(QueryId);
        if (Error is not null)
        {
            writer.WriteString(Error);
        }
    }
}

public sealed class MessagesUploadMediaFunc : ITLMethod<IMessageMedia>
{
    public uint ConstructorId => 0x14967978u;
    public string? BusinessConnectionId { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputMedia Media { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (BusinessConnectionId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (BusinessConnectionId is not null)
        {
            writer.WriteString(BusinessConnectionId);
        }
        Peer.Write(writer);
        Media.Write(writer);
    }
}

public sealed class MessagesSendScreenshotNotificationFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xa1405817u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputReplyTo ReplyTo { get; set; } = null!;
    public long RandomId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        ReplyTo.Write(writer);
        writer.WriteInt64(RandomId);
    }
}

public sealed class MessagesGetFavedStickersFunc : ITLMethod<IMessagesFavedStickers>
{
    public uint ConstructorId => 0x04f1aaa9u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesFaveStickerFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb9ffc55bu;
    public IInputDocument Id { get; set; } = null!;
    public bool Unfave { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        writer.WriteBool(Unfave);
    }
}

public sealed class MessagesGetUnreadMentionsFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0xf107e790u;
    public IInputPeer Peer { get; set; } = null!;
    public int? TopMsgId { get; set; }
    public int OffsetId { get; set; }
    public int AddOffset { get; set; }
    public int Limit { get; set; }
    public int MaxId { get; set; }
    public int MinId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TopMsgId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(AddOffset);
        writer.WriteInt32(Limit);
        writer.WriteInt32(MaxId);
        writer.WriteInt32(MinId);
    }
}

public sealed class MessagesReadMentionsFunc : ITLMethod<IMessagesAffectedHistory>
{
    public uint ConstructorId => 0x36e5bf4du;
    public IInputPeer Peer { get; set; } = null!;
    public int? TopMsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TopMsgId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
    }
}

public sealed class MessagesGetRecentLocationsFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x702a40e0u;
    public IInputPeer Peer { get; set; } = null!;
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesSendMultiMediaFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x1bf89d74u;
    public bool Silent { get; set; }
    public bool Background { get; set; }
    public bool ClearDraft { get; set; }
    public bool Noforwards { get; set; }
    public bool UpdateStickersetsOrder { get; set; }
    public bool InvertMedia { get; set; }
    public bool AllowPaidFloodskip { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputReplyTo? ReplyTo { get; set; }
    public List<IInputSingleMedia> MultiMedia { get; set; } = [];
    public int? ScheduleDate { get; set; }
    public IInputPeer? SendAs { get; set; }
    public IInputQuickReplyShortcut? QuickReplyShortcut { get; set; }
    public long? Effect { get; set; }
    public long? AllowPaidStars { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Silent) flags |= 1 << 5;
        if (Background) flags |= 1 << 6;
        if (ClearDraft) flags |= 1 << 7;
        if (Noforwards) flags |= 1 << 14;
        if (UpdateStickersetsOrder) flags |= 1 << 15;
        if (InvertMedia) flags |= 1 << 16;
        if (AllowPaidFloodskip) flags |= 1 << 19;
        if (ReplyTo is not null) flags |= 1 << 0;
        if (ScheduleDate is not null) flags |= 1 << 10;
        if (SendAs is not null) flags |= 1 << 13;
        if (QuickReplyShortcut is not null) flags |= 1 << 17;
        if (Effect is not null) flags |= 1 << 18;
        if (AllowPaidStars is not null) flags |= 1 << 21;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (ReplyTo is not null)
        {
            ReplyTo.Write(writer);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(MultiMedia.Count);
        foreach (var item_0 in MultiMedia)
        {
            item_0.Write(writer);
        }
        if (ScheduleDate is not null)
        {
            writer.WriteInt32(ScheduleDate.Value);
        }
        if (SendAs is not null)
        {
            SendAs.Write(writer);
        }
        if (QuickReplyShortcut is not null)
        {
            QuickReplyShortcut.Write(writer);
        }
        if (Effect is not null)
        {
            writer.WriteInt64(Effect.Value);
        }
        if (AllowPaidStars is not null)
        {
            writer.WriteInt64(AllowPaidStars.Value);
        }
    }
}

public sealed class MessagesUploadEncryptedFileFunc : ITLMethod<IEncryptedFile>
{
    public uint ConstructorId => 0x5057c497u;
    public IInputEncryptedChat Peer { get; set; } = null!;
    public IInputEncryptedFile File { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        File.Write(writer);
    }
}

public sealed class MessagesSearchStickerSetsFunc : ITLMethod<IMessagesFoundStickerSets>
{
    public uint ConstructorId => 0x35705b8au;
    public bool ExcludeFeatured { get; set; }
    public string Q { get; set; } = string.Empty;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ExcludeFeatured) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Q);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetSplitRangesFunc : ITLMethod<List<IMessageRange>>
{
    public uint ConstructorId => 0x1cff7e08u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesMarkDialogUnreadFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8c5006f8u;
    public bool Unread { get; set; }
    public IInputPeer? ParentPeer { get; set; }
    public IInputDialogPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Unread) flags |= 1 << 0;
        if (ParentPeer is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        if (ParentPeer is not null)
        {
            ParentPeer.Write(writer);
        }
        Peer.Write(writer);
    }
}

public sealed class MessagesGetDialogUnreadMarksFunc : ITLMethod<List<IDialogPeer>>
{
    public uint ConstructorId => 0x21202222u;
    public IInputPeer? ParentPeer { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ParentPeer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (ParentPeer is not null)
        {
            ParentPeer.Write(writer);
        }
    }
}

public sealed class MessagesClearAllDraftsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x7e58ee9cu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesUpdatePinnedMessageFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd2aaf7ecu;
    public bool Silent { get; set; }
    public bool Unpin { get; set; }
    public bool PmOneside { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Silent) flags |= 1 << 0;
        if (Unpin) flags |= 1 << 1;
        if (PmOneside) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
    }
}

public sealed class MessagesSendVoteFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x10ea6184u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public List<byte[]> Options { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Options.Count);
        foreach (var item_0 in Options)
        {
            writer.WriteBytes(item_0);
        }
    }
}

public sealed class MessagesGetPollResultsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xeda3e33bu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public long PollHash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteInt64(PollHash);
    }
}

public sealed class MessagesGetOnlinesFunc : ITLMethod<IChatOnlines>
{
    public uint ConstructorId => 0x6e2be050u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class MessagesEditChatAboutFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xdef60797u;
    public IInputPeer Peer { get; set; } = null!;
    public string About { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteString(About);
    }
}

public sealed class MessagesEditChatDefaultBannedRightsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xa5866b41u;
    public IInputPeer Peer { get; set; } = null!;
    public IChatBannedRights BannedRights { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        BannedRights.Write(writer);
    }
}

public sealed class MessagesGetEmojiKeywordsFunc : ITLMethod<IEmojiKeywordsDifference>
{
    public uint ConstructorId => 0x35a0e062u;
    public string LangCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(LangCode);
    }
}

public sealed class MessagesGetEmojiKeywordsDifferenceFunc : ITLMethod<IEmojiKeywordsDifference>
{
    public uint ConstructorId => 0x1508b6afu;
    public string LangCode { get; set; } = string.Empty;
    public int FromVersion { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(LangCode);
        writer.WriteInt32(FromVersion);
    }
}

public sealed class MessagesGetEmojiKeywordsLanguagesFunc : ITLMethod<List<IEmojiLanguage>>
{
    public uint ConstructorId => 0x4e9963b2u;
    public List<string> LangCodes { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(LangCodes.Count);
        foreach (var item_0 in LangCodes)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class MessagesGetEmojiURLFunc : ITLMethod<IEmojiURL>
{
    public uint ConstructorId => 0xd5b10c26u;
    public string LangCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(LangCode);
    }
}

public sealed class MessagesGetSearchCountersFunc : ITLMethod<List<IMessagesSearchCounter>>
{
    public uint ConstructorId => 0x1bbcf300u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputPeer? SavedPeerId { get; set; }
    public int? TopMsgId { get; set; }
    public List<IMessagesFilter> Filters { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (SavedPeerId is not null) flags |= 1 << 2;
        if (TopMsgId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (SavedPeerId is not null)
        {
            SavedPeerId.Write(writer);
        }
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Filters.Count);
        foreach (var item_0 in Filters)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesRequestUrlAuthFunc : ITLMethod<IUrlAuthResult>
{
    public uint ConstructorId => 0x894cc99cu;
    public IInputPeer? Peer { get; set; }
    public int? MsgId { get; set; }
    public int? ButtonId { get; set; }
    public string? Url { get; set; }
    public string? InAppOrigin { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Peer is not null) flags |= 1 << 1;
        if (MsgId is not null) flags |= 1 << 1;
        if (ButtonId is not null) flags |= 1 << 1;
        if (Url is not null) flags |= 1 << 2;
        if (InAppOrigin is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        if (MsgId is not null)
        {
            writer.WriteInt32(MsgId.Value);
        }
        if (ButtonId is not null)
        {
            writer.WriteInt32(ButtonId.Value);
        }
        if (Url is not null)
        {
            writer.WriteString(Url);
        }
        if (InAppOrigin is not null)
        {
            writer.WriteString(InAppOrigin);
        }
    }
}

public sealed class MessagesAcceptUrlAuthFunc : ITLMethod<IUrlAuthResult>
{
    public uint ConstructorId => 0x18dd4e92u;
    public bool WriteAllowed { get; set; }
    public bool SharePhoneNumber { get; set; }
    public IInputPeer? Peer { get; set; }
    public int? MsgId { get; set; }
    public int? ButtonId { get; set; }
    public string? Url { get; set; }
    public string? MatchCode { get; set; }
    public IInputTonConnectOauthSession? TonconnectSession { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (WriteAllowed) flags |= 1 << 0;
        if (SharePhoneNumber) flags |= 1 << 3;
        if (Peer is not null) flags |= 1 << 1;
        if (MsgId is not null) flags |= 1 << 1;
        if (ButtonId is not null) flags |= 1 << 1;
        if (Url is not null) flags |= 1 << 2;
        if (MatchCode is not null) flags |= 1 << 4;
        if (TonconnectSession is not null) flags |= 1 << 5;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        if (MsgId is not null)
        {
            writer.WriteInt32(MsgId.Value);
        }
        if (ButtonId is not null)
        {
            writer.WriteInt32(ButtonId.Value);
        }
        if (Url is not null)
        {
            writer.WriteString(Url);
        }
        if (MatchCode is not null)
        {
            writer.WriteString(MatchCode);
        }
        if (TonconnectSession is not null)
        {
            TonconnectSession.Write(writer);
        }
    }
}

public sealed class MessagesHidePeerSettingsBarFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4facb138u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class MessagesGetScheduledHistoryFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0xf516760bu;
    public IInputPeer Peer { get; set; } = null!;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetScheduledMessagesFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0xbdbb0464u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesSendScheduledMessagesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xbd38850au;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesDeleteScheduledMessagesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x59ae2b16u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesGetPollVotesFunc : ITLMethod<IMessagesVotesList>
{
    public uint ConstructorId => 0xb86e380eu;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public byte[]? Option { get; set; }
    public string? Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Option is not null) flags |= 1 << 0;
        if (Offset is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        if (Option is not null)
        {
            writer.WriteBytes(Option);
        }
        if (Offset is not null)
        {
            writer.WriteString(Offset);
        }
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesToggleStickerSetsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb5052feau;
    public bool Uninstall { get; set; }
    public bool Archive { get; set; }
    public bool Unarchive { get; set; }
    public List<IInputStickerSet> Stickersets { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Uninstall) flags |= 1 << 0;
        if (Archive) flags |= 1 << 1;
        if (Unarchive) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Stickersets.Count);
        foreach (var item_0 in Stickersets)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesGetDialogFiltersFunc : ITLMethod<IMessagesDialogFilters>
{
    public uint ConstructorId => 0xefd48c89u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesGetSuggestedDialogFiltersFunc : ITLMethod<List<IDialogFilterSuggested>>
{
    public uint ConstructorId => 0xa29cd42cu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesUpdateDialogFilterFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1ad4a04au;
    public int Id { get; set; }
    public IDialogFilter? Filter { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Filter is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt32(Id);
        if (Filter is not null)
        {
            Filter.Write(writer);
        }
    }
}

public sealed class MessagesUpdateDialogFiltersOrderFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xc563c1e4u;
    public List<int> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesGetOldFeaturedStickersFunc : ITLMethod<IMessagesFeaturedStickers>
{
    public uint ConstructorId => 0x7ed094a1u;
    public int Offset { get; set; }
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Offset);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetRepliesFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x22ddd30cu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public int OffsetId { get; set; }
    public int OffsetDate { get; set; }
    public int AddOffset { get; set; }
    public int Limit { get; set; }
    public int MaxId { get; set; }
    public int MinId { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(OffsetDate);
        writer.WriteInt32(AddOffset);
        writer.WriteInt32(Limit);
        writer.WriteInt32(MaxId);
        writer.WriteInt32(MinId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetDiscussionMessageFunc : ITLMethod<IMessagesDiscussionMessage>
{
    public uint ConstructorId => 0x446972fdu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class MessagesReadDiscussionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf731a9f4u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public int ReadMaxId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteInt32(ReadMaxId);
    }
}

public sealed class MessagesUnpinAllMessagesFunc : ITLMethod<IMessagesAffectedHistory>
{
    public uint ConstructorId => 0x062dd747u;
    public IInputPeer Peer { get; set; } = null!;
    public int? TopMsgId { get; set; }
    public IInputPeer? SavedPeerId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TopMsgId is not null) flags |= 1 << 0;
        if (SavedPeerId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
        if (SavedPeerId is not null)
        {
            SavedPeerId.Write(writer);
        }
    }
}

public sealed class MessagesDeleteChatFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x5bd0ee50u;
    public long ChatId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ChatId);
    }
}

public sealed class MessagesDeletePhoneCallHistoryFunc : ITLMethod<IMessagesAffectedFoundMessages>
{
    public uint ConstructorId => 0xf9cbe409u;
    public bool Revoke { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Revoke) flags |= 1 << 0;
        writer.WriteInt32(flags);
    }
}

public sealed class MessagesCheckHistoryImportFunc : ITLMethod<IMessagesHistoryImportParsed>
{
    public uint ConstructorId => 0x43fe19f3u;
    public string ImportHead { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(ImportHead);
    }
}

public sealed class MessagesInitHistoryImportFunc : ITLMethod<IMessagesHistoryImport>
{
    public uint ConstructorId => 0x34090c3bu;
    public IInputPeer Peer { get; set; } = null!;
    public IInputFile File { get; set; } = null!;
    public int MediaCount { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        File.Write(writer);
        writer.WriteInt32(MediaCount);
    }
}

public sealed class MessagesUploadImportedMediaFunc : ITLMethod<IMessageMedia>
{
    public uint ConstructorId => 0x2a862092u;
    public IInputPeer Peer { get; set; } = null!;
    public long ImportId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public IInputMedia Media { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt64(ImportId);
        writer.WriteString(FileName);
        Media.Write(writer);
    }
}

public sealed class MessagesStartHistoryImportFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb43df344u;
    public IInputPeer Peer { get; set; } = null!;
    public long ImportId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt64(ImportId);
    }
}

public sealed class MessagesGetExportedChatInvitesFunc : ITLMethod<IMessagesExportedChatInvites>
{
    public uint ConstructorId => 0xa2b5a3f6u;
    public bool Revoked { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser AdminId { get; set; } = null!;
    public int? OffsetDate { get; set; }
    public string? OffsetLink { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Revoked) flags |= 1 << 3;
        if (OffsetDate is not null) flags |= 1 << 2;
        if (OffsetLink is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        AdminId.Write(writer);
        if (OffsetDate is not null)
        {
            writer.WriteInt32(OffsetDate.Value);
        }
        if (OffsetLink is not null)
        {
            writer.WriteString(OffsetLink);
        }
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesGetExportedChatInviteFunc : ITLMethod<IMessagesExportedChatInvite>
{
    public uint ConstructorId => 0x73746f5cu;
    public IInputPeer Peer { get; set; } = null!;
    public string Link { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteString(Link);
    }
}

public sealed class MessagesEditExportedChatInviteFunc : ITLMethod<IMessagesExportedChatInvite>
{
    public uint ConstructorId => 0xbdca2f75u;
    public bool Revoked { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string Link { get; set; } = string.Empty;
    public int? ExpireDate { get; set; }
    public int? UsageLimit { get; set; }
    public bool? RequestNeeded { get; set; }
    public string? Title { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Revoked) flags |= 1 << 2;
        if (ExpireDate is not null) flags |= 1 << 0;
        if (UsageLimit is not null) flags |= 1 << 1;
        if (RequestNeeded is not null) flags |= 1 << 3;
        if (Title is not null) flags |= 1 << 4;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(Link);
        if (ExpireDate is not null)
        {
            writer.WriteInt32(ExpireDate.Value);
        }
        if (UsageLimit is not null)
        {
            writer.WriteInt32(UsageLimit.Value);
        }
        if (RequestNeeded is not null)
        {
            writer.WriteBool(RequestNeeded.Value);
        }
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
    }
}

public sealed class MessagesDeleteRevokedExportedChatInvitesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x56987bd5u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser AdminId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        AdminId.Write(writer);
    }
}

public sealed class MessagesDeleteExportedChatInviteFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xd464a42bu;
    public IInputPeer Peer { get; set; } = null!;
    public string Link { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteString(Link);
    }
}

public sealed class MessagesGetAdminsWithInvitesFunc : ITLMethod<IMessagesChatAdminsWithInvites>
{
    public uint ConstructorId => 0x3920e6efu;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class MessagesGetChatInviteImportersFunc : ITLMethod<IMessagesChatInviteImporters>
{
    public uint ConstructorId => 0xdf04dd4eu;
    public bool Requested { get; set; }
    public bool SubscriptionExpired { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string? Link { get; set; }
    public string? Q { get; set; }
    public int OffsetDate { get; set; }
    public IInputUser OffsetUser { get; set; } = null!;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Requested) flags |= 1 << 0;
        if (SubscriptionExpired) flags |= 1 << 3;
        if (Link is not null) flags |= 1 << 1;
        if (Q is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (Link is not null)
        {
            writer.WriteString(Link);
        }
        if (Q is not null)
        {
            writer.WriteString(Q);
        }
        writer.WriteInt32(OffsetDate);
        OffsetUser.Write(writer);
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesSetHistoryTTLFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xb80e5fe4u;
    public IInputPeer Peer { get; set; } = null!;
    public int Period { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Period);
    }
}

public sealed class MessagesCheckHistoryImportPeerFunc : ITLMethod<IMessagesCheckedHistoryImportPeer>
{
    public uint ConstructorId => 0x5dc60f03u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class MessagesSetChatThemeFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x081202c9u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputChatTheme Theme { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        Theme.Write(writer);
    }
}

public sealed class MessagesGetMessageReadParticipantsFunc : ITLMethod<List<IReadParticipantDate>>
{
    public uint ConstructorId => 0x31c1c44fu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class MessagesGetSearchResultsCalendarFunc : ITLMethod<IMessagesSearchResultsCalendar>
{
    public uint ConstructorId => 0x6aa3f6bdu;
    public IInputPeer Peer { get; set; } = null!;
    public IInputPeer? SavedPeerId { get; set; }
    public IMessagesFilter Filter { get; set; } = null!;
    public int OffsetId { get; set; }
    public int OffsetDate { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (SavedPeerId is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (SavedPeerId is not null)
        {
            SavedPeerId.Write(writer);
        }
        Filter.Write(writer);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(OffsetDate);
    }
}

public sealed class MessagesGetSearchResultsPositionsFunc : ITLMethod<IMessagesSearchResultsPositions>
{
    public uint ConstructorId => 0x9c7f2f10u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputPeer? SavedPeerId { get; set; }
    public IMessagesFilter Filter { get; set; } = null!;
    public int OffsetId { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (SavedPeerId is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (SavedPeerId is not null)
        {
            SavedPeerId.Write(writer);
        }
        Filter.Write(writer);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesHideChatJoinRequestFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x7fe7e815u;
    public bool Approved { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Approved) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        UserId.Write(writer);
    }
}

public sealed class MessagesHideAllChatJoinRequestsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xe085f4eau;
    public bool Approved { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string? Link { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Approved) flags |= 1 << 0;
        if (Link is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (Link is not null)
        {
            writer.WriteString(Link);
        }
    }
}

public sealed class MessagesToggleNoForwardsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xb2081a35u;
    public IInputPeer Peer { get; set; } = null!;
    public bool Enabled { get; set; }
    public int? RequestMsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (RequestMsgId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteBool(Enabled);
        if (RequestMsgId is not null)
        {
            writer.WriteInt32(RequestMsgId.Value);
        }
    }
}

public sealed class MessagesSaveDefaultSendAsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xccfddf96u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputPeer SendAs { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        SendAs.Write(writer);
    }
}

public sealed class MessagesSendReactionFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd30d78d4u;
    public bool Big { get; set; }
    public bool AddToRecent { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public List<IReaction>? Reaction { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Big) flags |= 1 << 1;
        if (AddToRecent) flags |= 1 << 2;
        if (Reaction is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        if (Reaction is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Reaction.Count);
            foreach (var item_0 in Reaction)
            {
                item_0.Write(writer);
            }
        }
    }
}

public sealed class MessagesGetMessagesReactionsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x8bba90e6u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesGetMessageReactionsListFunc : ITLMethod<IMessagesMessageReactionsList>
{
    public uint ConstructorId => 0x461b3f48u;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public IReaction? Reaction { get; set; }
    public string? Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Reaction is not null) flags |= 1 << 0;
        if (Offset is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        if (Reaction is not null)
        {
            Reaction.Write(writer);
        }
        if (Offset is not null)
        {
            writer.WriteString(Offset);
        }
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesSetChatAvailableReactionsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x864b2581u;
    public IInputPeer Peer { get; set; } = null!;
    public IChatReactions AvailableReactions { get; set; } = null!;
    public int? ReactionsLimit { get; set; }
    public bool? PaidEnabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ReactionsLimit is not null) flags |= 1 << 0;
        if (PaidEnabled is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        AvailableReactions.Write(writer);
        if (ReactionsLimit is not null)
        {
            writer.WriteInt32(ReactionsLimit.Value);
        }
        if (PaidEnabled is not null)
        {
            writer.WriteBool(PaidEnabled.Value);
        }
    }
}

public sealed class MessagesGetAvailableReactionsFunc : ITLMethod<IMessagesAvailableReactions>
{
    public uint ConstructorId => 0x18dea0acu;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class MessagesSetDefaultReactionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4f47a016u;
    public IReaction Reaction { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Reaction.Write(writer);
    }
}

public sealed class MessagesTranslateTextFunc : ITLMethod<IMessagesTranslatedText>
{
    public uint ConstructorId => 0xf635d2efu;
    public IInputPeer? Peer { get; set; }
    public List<int>? Id { get; set; }
    public List<ITextWithEntities>? Text { get; set; }
    public string ToLang { get; set; } = string.Empty;
    public string? Tone { get; set; }
    public string? Ref { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Peer is not null) flags |= 1 << 0;
        if (Id is not null) flags |= 1 << 0;
        if (Text is not null) flags |= 1 << 1;
        if (Tone is not null) flags |= 1 << 2;
        if (Ref is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        if (Id is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Id.Count);
            foreach (var item_0 in Id)
            {
                writer.WriteInt32(item_0);
            }
        }
        if (Text is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Text.Count);
            foreach (var item_0 in Text)
            {
                item_0.Write(writer);
            }
        }
        writer.WriteString(ToLang);
        if (Tone is not null)
        {
            writer.WriteString(Tone);
        }
        if (Ref is not null)
        {
            writer.WriteString(Ref);
        }
    }
}

public sealed class MessagesGetUnreadReactionsFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0xbd7f90acu;
    public IInputPeer Peer { get; set; } = null!;
    public int? TopMsgId { get; set; }
    public IInputPeer? SavedPeerId { get; set; }
    public int OffsetId { get; set; }
    public int AddOffset { get; set; }
    public int Limit { get; set; }
    public int MaxId { get; set; }
    public int MinId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TopMsgId is not null) flags |= 1 << 0;
        if (SavedPeerId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
        if (SavedPeerId is not null)
        {
            SavedPeerId.Write(writer);
        }
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(AddOffset);
        writer.WriteInt32(Limit);
        writer.WriteInt32(MaxId);
        writer.WriteInt32(MinId);
    }
}

public sealed class MessagesReadReactionsFunc : ITLMethod<IMessagesAffectedHistory>
{
    public uint ConstructorId => 0x9ec44f93u;
    public IInputPeer Peer { get; set; } = null!;
    public int? TopMsgId { get; set; }
    public IInputPeer? SavedPeerId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TopMsgId is not null) flags |= 1 << 0;
        if (SavedPeerId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
        if (SavedPeerId is not null)
        {
            SavedPeerId.Write(writer);
        }
    }
}

public sealed class MessagesSearchSentMediaFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x107e31a0u;
    public string Q { get; set; } = string.Empty;
    public IMessagesFilter Filter { get; set; } = null!;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Q);
        Filter.Write(writer);
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesGetAttachMenuBotsFunc : ITLMethod<IAttachMenuBots>
{
    public uint ConstructorId => 0x16fcc2cbu;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetAttachMenuBotFunc : ITLMethod<IAttachMenuBotsBot>
{
    public uint ConstructorId => 0x77216192u;
    public IInputUser Bot { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
    }
}

public sealed class MessagesToggleBotInAttachMenuFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x69f59d69u;
    public bool WriteAllowed { get; set; }
    public IInputUser Bot { get; set; } = null!;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (WriteAllowed) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Bot.Write(writer);
        writer.WriteBool(Enabled);
    }
}

public sealed class MessagesRequestWebViewFunc : ITLMethod<IWebViewResult>
{
    public uint ConstructorId => 0x269dc2c1u;
    public bool FromBotMenu { get; set; }
    public bool Silent { get; set; }
    public bool Compact { get; set; }
    public bool Fullscreen { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser Bot { get; set; } = null!;
    public string? Url { get; set; }
    public string? StartParam { get; set; }
    public IDataJSON? ThemeParams { get; set; }
    public string Platform { get; set; } = string.Empty;
    public IInputReplyTo? ReplyTo { get; set; }
    public IInputPeer? SendAs { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (FromBotMenu) flags |= 1 << 4;
        if (Silent) flags |= 1 << 5;
        if (Compact) flags |= 1 << 7;
        if (Fullscreen) flags |= 1 << 8;
        if (Url is not null) flags |= 1 << 1;
        if (StartParam is not null) flags |= 1 << 3;
        if (ThemeParams is not null) flags |= 1 << 2;
        if (ReplyTo is not null) flags |= 1 << 0;
        if (SendAs is not null) flags |= 1 << 13;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        Bot.Write(writer);
        if (Url is not null)
        {
            writer.WriteString(Url);
        }
        if (StartParam is not null)
        {
            writer.WriteString(StartParam);
        }
        if (ThemeParams is not null)
        {
            ThemeParams.Write(writer);
        }
        writer.WriteString(Platform);
        if (ReplyTo is not null)
        {
            ReplyTo.Write(writer);
        }
        if (SendAs is not null)
        {
            SendAs.Write(writer);
        }
    }
}

public sealed class MessagesProlongWebViewFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb0d81a83u;
    public bool Silent { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser Bot { get; set; } = null!;
    public long QueryId { get; set; }
    public IInputReplyTo? ReplyTo { get; set; }
    public IInputPeer? SendAs { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Silent) flags |= 1 << 5;
        if (ReplyTo is not null) flags |= 1 << 0;
        if (SendAs is not null) flags |= 1 << 13;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        Bot.Write(writer);
        writer.WriteInt64(QueryId);
        if (ReplyTo is not null)
        {
            ReplyTo.Write(writer);
        }
        if (SendAs is not null)
        {
            SendAs.Write(writer);
        }
    }
}

public sealed class MessagesRequestSimpleWebViewFunc : ITLMethod<IWebViewResult>
{
    public uint ConstructorId => 0x413a3e73u;
    public bool FromSwitchWebview { get; set; }
    public bool FromSideMenu { get; set; }
    public bool Compact { get; set; }
    public bool Fullscreen { get; set; }
    public IInputUser Bot { get; set; } = null!;
    public string? Url { get; set; }
    public string? StartParam { get; set; }
    public IDataJSON? ThemeParams { get; set; }
    public string Platform { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (FromSwitchWebview) flags |= 1 << 1;
        if (FromSideMenu) flags |= 1 << 2;
        if (Compact) flags |= 1 << 7;
        if (Fullscreen) flags |= 1 << 8;
        if (Url is not null) flags |= 1 << 3;
        if (StartParam is not null) flags |= 1 << 4;
        if (ThemeParams is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Bot.Write(writer);
        if (Url is not null)
        {
            writer.WriteString(Url);
        }
        if (StartParam is not null)
        {
            writer.WriteString(StartParam);
        }
        if (ThemeParams is not null)
        {
            ThemeParams.Write(writer);
        }
        writer.WriteString(Platform);
    }
}

public sealed class MessagesSendWebViewResultMessageFunc : ITLMethod<IWebViewMessageSent>
{
    public uint ConstructorId => 0x0a4314f5u;
    public string BotQueryId { get; set; } = string.Empty;
    public IInputBotInlineResult Result { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(BotQueryId);
        Result.Write(writer);
    }
}

public sealed class MessagesSendWebViewDataFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xdc0242c8u;
    public IInputUser Bot { get; set; } = null!;
    public long RandomId { get; set; }
    public string ButtonText { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteInt64(RandomId);
        writer.WriteString(ButtonText);
        writer.WriteString(Data);
    }
}

public sealed class MessagesTranscribeAudioFunc : ITLMethod<IMessagesTranscribedAudio>
{
    public uint ConstructorId => 0x269e9a49u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class MessagesRateTranscribedAudioFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x7f1d072fu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public long TranscriptionId { get; set; }
    public bool Good { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteInt64(TranscriptionId);
        writer.WriteBool(Good);
    }
}

public sealed class MessagesGetCustomEmojiDocumentsFunc : ITLMethod<List<IDocument>>
{
    public uint ConstructorId => 0xd9ab0f54u;
    public List<long> DocumentId { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(DocumentId.Count);
        foreach (var item_0 in DocumentId)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class MessagesGetEmojiStickersFunc : ITLMethod<IMessagesAllStickers>
{
    public uint ConstructorId => 0xfbfca18fu;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetFeaturedEmojiStickersFunc : ITLMethod<IMessagesFeaturedStickers>
{
    public uint ConstructorId => 0x0ecf6736u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesReportReactionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x3f64c076u;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public IInputPeer ReactionPeer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        ReactionPeer.Write(writer);
    }
}

public sealed class MessagesGetTopReactionsFunc : ITLMethod<IMessagesReactions>
{
    public uint ConstructorId => 0xbb8125bau;
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetRecentReactionsFunc : ITLMethod<IMessagesReactions>
{
    public uint ConstructorId => 0x39461db2u;
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesClearRecentReactionsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x9dfeefb4u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesGetExtendedMediaFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x84f80814u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesSetDefaultHistoryTTLFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x9eb51445u;
    public int Period { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Period);
    }
}

public sealed class MessagesGetDefaultHistoryTTLFunc : ITLMethod<IDefaultHistoryTTL>
{
    public uint ConstructorId => 0x658b7188u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesSendBotRequestedPeerFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x6c5cf2a7u;
    public IInputPeer Peer { get; set; } = null!;
    public int? MsgId { get; set; }
    public string? WebappReqId { get; set; }
    public int ButtonId { get; set; }
    public List<IInputPeer> RequestedPeers { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (MsgId is not null) flags |= 1 << 0;
        if (WebappReqId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (MsgId is not null)
        {
            writer.WriteInt32(MsgId.Value);
        }
        if (WebappReqId is not null)
        {
            writer.WriteString(WebappReqId);
        }
        writer.WriteInt32(ButtonId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(RequestedPeers.Count);
        foreach (var item_0 in RequestedPeers)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesGetEmojiGroupsFunc : ITLMethod<IMessagesEmojiGroups>
{
    public uint ConstructorId => 0x7488ce5bu;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class MessagesGetEmojiStatusGroupsFunc : ITLMethod<IMessagesEmojiGroups>
{
    public uint ConstructorId => 0x2ecd56cdu;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class MessagesGetEmojiProfilePhotoGroupsFunc : ITLMethod<IMessagesEmojiGroups>
{
    public uint ConstructorId => 0x21a548f3u;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class MessagesSearchCustomEmojiFunc : ITLMethod<IEmojiList>
{
    public uint ConstructorId => 0x2c11c0d7u;
    public string Emoticon { get; set; } = string.Empty;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Emoticon);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesTogglePeerTranslationsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xe47cb579u;
    public bool Disabled { get; set; }
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Disabled) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
    }
}

public sealed class MessagesGetBotAppFunc : ITLMethod<IMessagesBotApp>
{
    public uint ConstructorId => 0x34fdc5c3u;
    public IInputBotApp App { get; set; } = null!;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        App.Write(writer);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesRequestAppWebViewFunc : ITLMethod<IWebViewResult>
{
    public uint ConstructorId => 0x53618bceu;
    public bool WriteAllowed { get; set; }
    public bool Compact { get; set; }
    public bool Fullscreen { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputBotApp App { get; set; } = null!;
    public string? StartParam { get; set; }
    public IDataJSON? ThemeParams { get; set; }
    public string Platform { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (WriteAllowed) flags |= 1 << 0;
        if (Compact) flags |= 1 << 7;
        if (Fullscreen) flags |= 1 << 8;
        if (StartParam is not null) flags |= 1 << 1;
        if (ThemeParams is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        App.Write(writer);
        if (StartParam is not null)
        {
            writer.WriteString(StartParam);
        }
        if (ThemeParams is not null)
        {
            ThemeParams.Write(writer);
        }
        writer.WriteString(Platform);
    }
}

public sealed class MessagesSetChatWallPaperFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x8ffacae1u;
    public bool ForBoth { get; set; }
    public bool Revert { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputWallPaper? Wallpaper { get; set; }
    public IWallPaperSettings? Settings { get; set; }
    public int? Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ForBoth) flags |= 1 << 3;
        if (Revert) flags |= 1 << 4;
        if (Wallpaper is not null) flags |= 1 << 0;
        if (Settings is not null) flags |= 1 << 2;
        if (Id is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (Wallpaper is not null)
        {
            Wallpaper.Write(writer);
        }
        if (Settings is not null)
        {
            Settings.Write(writer);
        }
        if (Id is not null)
        {
            writer.WriteInt32(Id.Value);
        }
    }
}

public sealed class MessagesSearchEmojiStickerSetsFunc : ITLMethod<IMessagesFoundStickerSets>
{
    public uint ConstructorId => 0x92b4494cu;
    public bool ExcludeFeatured { get; set; }
    public string Q { get; set; } = string.Empty;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ExcludeFeatured) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Q);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetSavedDialogsFunc : ITLMethod<IMessagesSavedDialogs>
{
    public uint ConstructorId => 0x1e91fc99u;
    public bool ExcludePinned { get; set; }
    public IInputPeer? ParentPeer { get; set; }
    public int OffsetDate { get; set; }
    public int OffsetId { get; set; }
    public IInputPeer OffsetPeer { get; set; } = null!;
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ExcludePinned) flags |= 1 << 0;
        if (ParentPeer is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        if (ParentPeer is not null)
        {
            ParentPeer.Write(writer);
        }
        writer.WriteInt32(OffsetDate);
        writer.WriteInt32(OffsetId);
        OffsetPeer.Write(writer);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetSavedHistoryFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x998ab009u;
    public IInputPeer? ParentPeer { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int OffsetId { get; set; }
    public int OffsetDate { get; set; }
    public int AddOffset { get; set; }
    public int Limit { get; set; }
    public int MaxId { get; set; }
    public int MinId { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ParentPeer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (ParentPeer is not null)
        {
            ParentPeer.Write(writer);
        }
        Peer.Write(writer);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(OffsetDate);
        writer.WriteInt32(AddOffset);
        writer.WriteInt32(Limit);
        writer.WriteInt32(MaxId);
        writer.WriteInt32(MinId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesDeleteSavedHistoryFunc : ITLMethod<IMessagesAffectedHistory>
{
    public uint ConstructorId => 0x4dc5085fu;
    public IInputPeer? ParentPeer { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int MaxId { get; set; }
    public int? MinDate { get; set; }
    public int? MaxDate { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ParentPeer is not null) flags |= 1 << 0;
        if (MinDate is not null) flags |= 1 << 2;
        if (MaxDate is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        if (ParentPeer is not null)
        {
            ParentPeer.Write(writer);
        }
        Peer.Write(writer);
        writer.WriteInt32(MaxId);
        if (MinDate is not null)
        {
            writer.WriteInt32(MinDate.Value);
        }
        if (MaxDate is not null)
        {
            writer.WriteInt32(MaxDate.Value);
        }
    }
}

public sealed class MessagesGetPinnedSavedDialogsFunc : ITLMethod<IMessagesSavedDialogs>
{
    public uint ConstructorId => 0xd63d94e0u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesToggleSavedDialogPinFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xac81bbdeu;
    public bool Pinned { get; set; }
    public IInputDialogPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Pinned) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
    }
}

public sealed class MessagesReorderPinnedSavedDialogsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8b716587u;
    public bool Force { get; set; }
    public List<IInputDialogPeer> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Force) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesGetSavedReactionTagsFunc : ITLMethod<IMessagesSavedReactionTags>
{
    public uint ConstructorId => 0x3637e05bu;
    public IInputPeer? Peer { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Peer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesUpdateSavedReactionTagFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x60297decu;
    public IReaction Reaction { get; set; } = null!;
    public string? Title { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Title is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Reaction.Write(writer);
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
    }
}

public sealed class MessagesGetDefaultTagReactionsFunc : ITLMethod<IMessagesReactions>
{
    public uint ConstructorId => 0xbdf93428u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetOutboxReadDateFunc : ITLMethod<IOutboxReadDate>
{
    public uint ConstructorId => 0x8c4bfe5du;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class MessagesGetQuickRepliesFunc : ITLMethod<IMessagesQuickReplies>
{
    public uint ConstructorId => 0xd483f2a8u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesReorderQuickRepliesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x60331907u;
    public List<int> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesCheckQuickReplyShortcutFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf1d0fbd3u;
    public string Shortcut { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Shortcut);
    }
}

public sealed class MessagesEditQuickReplyShortcutFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x5c003cefu;
    public int ShortcutId { get; set; }
    public string Shortcut { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(ShortcutId);
        writer.WriteString(Shortcut);
    }
}

public sealed class MessagesDeleteQuickReplyShortcutFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x3cc04740u;
    public int ShortcutId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(ShortcutId);
    }
}

public sealed class MessagesGetQuickReplyMessagesFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x94a495c3u;
    public int ShortcutId { get; set; }
    public List<int>? Id { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Id is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt32(ShortcutId);
        if (Id is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Id.Count);
            foreach (var item_0 in Id)
            {
                writer.WriteInt32(item_0);
            }
        }
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesSendQuickReplyMessagesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x6c750de1u;
    public IInputPeer Peer { get; set; } = null!;
    public int ShortcutId { get; set; }
    public List<int> Id { get; set; } = [];
    public List<long> RandomId { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(ShortcutId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(RandomId.Count);
        foreach (var item_0 in RandomId)
        {
            writer.WriteInt64(item_0);
        }
    }
}

public sealed class MessagesDeleteQuickReplyMessagesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xe105e910u;
    public int ShortcutId { get; set; }
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(ShortcutId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesToggleDialogFilterTagsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xfd2dda49u;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBool(Enabled);
    }
}

public sealed class MessagesGetMyStickersFunc : ITLMethod<IMessagesMyStickers>
{
    public uint ConstructorId => 0xd0b5e1fcu;
    public long OffsetId { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(OffsetId);
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesGetEmojiStickerGroupsFunc : ITLMethod<IMessagesEmojiGroups>
{
    public uint ConstructorId => 0x1dd840f5u;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class MessagesGetAvailableEffectsFunc : ITLMethod<IMessagesAvailableEffects>
{
    public uint ConstructorId => 0xdea20a39u;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class MessagesEditFactCheckFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x0589ee75u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public ITextWithEntities Text { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        Text.Write(writer);
    }
}

public sealed class MessagesDeleteFactCheckFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd1da940cu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class MessagesGetFactCheckFunc : ITLMethod<List<IFactCheck>>
{
    public uint ConstructorId => 0xb9cdc5eeu;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> MsgId { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(MsgId.Count);
        foreach (var item_0 in MsgId)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesRequestMainWebViewFunc : ITLMethod<IWebViewResult>
{
    public uint ConstructorId => 0xc9e01e7bu;
    public bool Compact { get; set; }
    public bool Fullscreen { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser Bot { get; set; } = null!;
    public string? StartParam { get; set; }
    public IDataJSON? ThemeParams { get; set; }
    public string Platform { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Compact) flags |= 1 << 7;
        if (Fullscreen) flags |= 1 << 8;
        if (StartParam is not null) flags |= 1 << 1;
        if (ThemeParams is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        Bot.Write(writer);
        if (StartParam is not null)
        {
            writer.WriteString(StartParam);
        }
        if (ThemeParams is not null)
        {
            ThemeParams.Write(writer);
        }
        writer.WriteString(Platform);
    }
}

public sealed class MessagesSendPaidReactionFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x58bbcb50u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public int Count { get; set; }
    public long RandomId { get; set; }
    public IPaidReactionPrivacy? Private { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Private is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteInt32(Count);
        writer.WriteInt64(RandomId);
        if (Private is not null)
        {
            Private.Write(writer);
        }
    }
}

public sealed class MessagesTogglePaidReactionPrivacyFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x435885b5u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public IPaidReactionPrivacy Private { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        Private.Write(writer);
    }
}

public sealed class MessagesGetPaidReactionPrivacyFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x472455aau;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesViewSponsoredMessageFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x269e3643u;
    public byte[] RandomId { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBytes(RandomId);
    }
}

public sealed class MessagesClickSponsoredMessageFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8235057eu;
    public bool Media { get; set; }
    public bool Fullscreen { get; set; }
    public byte[] RandomId { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Media) flags |= 1 << 0;
        if (Fullscreen) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteBytes(RandomId);
    }
}

public sealed class MessagesReportSponsoredMessageFunc : ITLMethod<IChannelsSponsoredMessageReportResult>
{
    public uint ConstructorId => 0x12cbf0c4u;
    public byte[] RandomId { get; set; } = [];
    public byte[] Option { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBytes(RandomId);
        writer.WriteBytes(Option);
    }
}

public sealed class MessagesGetSponsoredMessagesFunc : ITLMethod<IMessagesSponsoredMessages>
{
    public uint ConstructorId => 0x3d6ce850u;
    public IInputPeer Peer { get; set; } = null!;
    public int? MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (MsgId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (MsgId is not null)
        {
            writer.WriteInt32(MsgId.Value);
        }
    }
}

public sealed class MessagesSavePreparedInlineMessageFunc : ITLMethod<IMessagesBotPreparedInlineMessage>
{
    public uint ConstructorId => 0xf21f7f2fu;
    public IInputBotInlineResult Result { get; set; } = null!;
    public IInputUser UserId { get; set; } = null!;
    public List<IInlineQueryPeerType>? PeerTypes { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (PeerTypes is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Result.Write(writer);
        UserId.Write(writer);
        if (PeerTypes is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(PeerTypes.Count);
            foreach (var item_0 in PeerTypes)
            {
                item_0.Write(writer);
            }
        }
    }
}

public sealed class MessagesGetPreparedInlineMessageFunc : ITLMethod<IMessagesPreparedInlineMessage>
{
    public uint ConstructorId => 0x857ebdb8u;
    public IInputUser Bot { get; set; } = null!;
    public string Id { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(Id);
    }
}

public sealed class MessagesSearchStickersFunc : ITLMethod<IMessagesFoundStickers>
{
    public uint ConstructorId => 0x29b1c66au;
    public bool Emojis { get; set; }
    public string Q { get; set; } = string.Empty;
    public string Emoticon { get; set; } = string.Empty;
    public List<string> LangCode { get; set; } = [];
    public int Offset { get; set; }
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Emojis) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Q);
        writer.WriteString(Emoticon);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(LangCode.Count);
        foreach (var item_0 in LangCode)
        {
            writer.WriteString(item_0);
        }
        writer.WriteInt32(Offset);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesReportMessagesDeliveryFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x5a6d7395u;
    public bool Push { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Push) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesGetSavedDialogsByIDFunc : ITLMethod<IMessagesSavedDialogs>
{
    public uint ConstructorId => 0x6f6f9c96u;
    public IInputPeer? ParentPeer { get; set; }
    public List<IInputPeer> Ids { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ParentPeer is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        if (ParentPeer is not null)
        {
            ParentPeer.Write(writer);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Ids.Count);
        foreach (var item_0 in Ids)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesReadSavedHistoryFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xba4a3b5bu;
    public IInputPeer ParentPeer { get; set; } = null!;
    public IInputPeer Peer { get; set; } = null!;
    public int MaxId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        ParentPeer.Write(writer);
        Peer.Write(writer);
        writer.WriteInt32(MaxId);
    }
}

public sealed class MessagesToggleTodoCompletedFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd3e03124u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public List<int> Completed { get; set; } = [];
    public List<int> Incompleted { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Completed.Count);
        foreach (var item_0 in Completed)
        {
            writer.WriteInt32(item_0);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Incompleted.Count);
        foreach (var item_0 in Incompleted)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesAppendTodoListFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x21a61057u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public List<ITodoItem> List { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(List.Count);
        foreach (var item_0 in List)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesToggleSuggestedPostApprovalFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x8107455cu;
    public bool Reject { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public int? ScheduleDate { get; set; }
    public string? RejectComment { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Reject) flags |= 1 << 1;
        if (ScheduleDate is not null) flags |= 1 << 0;
        if (RejectComment is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        if (ScheduleDate is not null)
        {
            writer.WriteInt32(ScheduleDate.Value);
        }
        if (RejectComment is not null)
        {
            writer.WriteString(RejectComment);
        }
    }
}

public sealed class MessagesGetForumTopicsFunc : ITLMethod<IMessagesForumTopics>
{
    public uint ConstructorId => 0xc68c219au;
    public IInputPeer Peer { get; set; } = null!;
    public string? Q { get; set; }
    public long? IconEmojiId { get; set; }
    public bool? Closed { get; set; }
    public int OffsetDate { get; set; }
    public int OffsetId { get; set; }
    public int OffsetTopic { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Q is not null) flags |= 1 << 0;
        if (IconEmojiId is not null) flags |= 1 << 1;
        if (Closed is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (Q is not null)
        {
            writer.WriteString(Q);
        }
        if (IconEmojiId is not null)
        {
            writer.WriteInt64(IconEmojiId.Value);
        }
        if (Closed is not null)
        {
            writer.WriteBool(Closed.Value);
        }
        writer.WriteInt32(OffsetDate);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(OffsetTopic);
        writer.WriteInt32(Limit);
    }
}

public sealed class MessagesGetForumTopicsByIDFunc : ITLMethod<IMessagesForumTopics>
{
    public uint ConstructorId => 0xaf0a4a08u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Topics { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Topics.Count);
        foreach (var item_0 in Topics)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesEditForumTopicFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xcecc1134u;
    public IInputPeer Peer { get; set; } = null!;
    public int TopicId { get; set; }
    public string? Title { get; set; }
    public long? IconEmojiId { get; set; }
    public bool? Closed { get; set; }
    public bool? Hidden { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Title is not null) flags |= 1 << 0;
        if (IconEmojiId is not null) flags |= 1 << 1;
        if (Closed is not null) flags |= 1 << 2;
        if (Hidden is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(TopicId);
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
        if (IconEmojiId is not null)
        {
            writer.WriteInt64(IconEmojiId.Value);
        }
        if (Closed is not null)
        {
            writer.WriteBool(Closed.Value);
        }
        if (Hidden is not null)
        {
            writer.WriteBool(Hidden.Value);
        }
    }
}

public sealed class MessagesUpdatePinnedForumTopicFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x175df251u;
    public IInputPeer Peer { get; set; } = null!;
    public int TopicId { get; set; }
    public bool Pinned { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(TopicId);
        writer.WriteBool(Pinned);
    }
}

public sealed class MessagesReorderPinnedForumTopicsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x0e7841f0u;
    public bool Force { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Force) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class MessagesCreateForumTopicFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x2f98c3d5u;
    public bool TitleMissing { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public int? IconColor { get; set; }
    public long? IconEmojiId { get; set; }
    public long RandomId { get; set; }
    public IInputPeer? SendAs { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TitleMissing) flags |= 1 << 4;
        if (IconColor is not null) flags |= 1 << 0;
        if (IconEmojiId is not null) flags |= 1 << 3;
        if (SendAs is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(Title);
        if (IconColor is not null)
        {
            writer.WriteInt32(IconColor.Value);
        }
        if (IconEmojiId is not null)
        {
            writer.WriteInt64(IconEmojiId.Value);
        }
        writer.WriteInt64(RandomId);
        if (SendAs is not null)
        {
            SendAs.Write(writer);
        }
    }
}

public sealed class MessagesDeleteTopicHistoryFunc : ITLMethod<IMessagesAffectedHistory>
{
    public uint ConstructorId => 0xd2816f10u;
    public IInputPeer Peer { get; set; } = null!;
    public int TopMsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(TopMsgId);
    }
}

public sealed class MessagesGetEmojiGameInfoFunc : ITLMethod<IMessagesEmojiGameInfo>
{
    public uint ConstructorId => 0xfb7e8ca7u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class MessagesSummarizeTextFunc : ITLMethod<ITextWithEntities>
{
    public uint ConstructorId => 0xabbbd346u;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public string? ToLang { get; set; }
    public string? Tone { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ToLang is not null) flags |= 1 << 0;
        if (Tone is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        if (ToLang is not null)
        {
            writer.WriteString(ToLang);
        }
        if (Tone is not null)
        {
            writer.WriteString(Tone);
        }
    }
}

public sealed class MessagesEditChatCreatorFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf743b857u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser UserId { get; set; } = null!;
    public IInputCheckPasswordSRP Password { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        UserId.Write(writer);
        Password.Write(writer);
    }
}

public sealed class MessagesGetFutureChatCreatorAfterLeaveFunc : ITLMethod<IUser>
{
    public uint ConstructorId => 0x3b7d0ea6u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class MessagesEditChatParticipantRankFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xa00f32b0u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;
    public string Rank { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        Participant.Write(writer);
        writer.WriteString(Rank);
    }
}

public sealed class MessagesDeclineUrlAuthFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x35436bbcu;
    public string Url { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Url);
    }
}

public sealed class MessagesCheckUrlAuthMatchCodeFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xc9a47b0bu;
    public string Url { get; set; } = string.Empty;
    public string MatchCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Url);
        writer.WriteString(MatchCode);
    }
}

public sealed class MessagesComposeMessageWithAIFunc : ITLMethod<IMessagesComposedMessageWithAI>
{
    public uint ConstructorId => 0xdaecc589u;
    public bool Proofread { get; set; }
    public bool Emojify { get; set; }
    public ITextWithEntities Text { get; set; } = null!;
    public string? TranslateToLang { get; set; }
    public IInputAiComposeTone? Tone { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Proofread) flags |= 1 << 0;
        if (Emojify) flags |= 1 << 3;
        if (TranslateToLang is not null) flags |= 1 << 1;
        if (Tone is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Text.Write(writer);
        if (TranslateToLang is not null)
        {
            writer.WriteString(TranslateToLang);
        }
        if (Tone is not null)
        {
            Tone.Write(writer);
        }
    }
}

public sealed class MessagesReportReadMetricsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4067c5e6u;
    public IInputPeer Peer { get; set; } = null!;
    public List<IInputMessageReadMetric> Metrics { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Metrics.Count);
        foreach (var item_0 in Metrics)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesReportMusicListenFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xddbcd819u;
    public IInputDocument Id { get; set; } = null!;
    public int ListenedDuration { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
        writer.WriteInt32(ListenedDuration);
    }
}

public sealed class MessagesAddPollAnswerFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x19bc4b6du;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public IPollAnswer Answer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        Answer.Write(writer);
    }
}

public sealed class MessagesDeletePollAnswerFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xac8505a5u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public byte[] Option { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteBytes(Option);
    }
}

public sealed class MessagesGetUnreadPollVotesFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x43286cf2u;
    public IInputPeer Peer { get; set; } = null!;
    public int? TopMsgId { get; set; }
    public int OffsetId { get; set; }
    public int AddOffset { get; set; }
    public int Limit { get; set; }
    public int MaxId { get; set; }
    public int MinId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TopMsgId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(AddOffset);
        writer.WriteInt32(Limit);
        writer.WriteInt32(MaxId);
        writer.WriteInt32(MinId);
    }
}

public sealed class MessagesReadPollVotesFunc : ITLMethod<IMessagesAffectedHistory>
{
    public uint ConstructorId => 0x1720b4d8u;
    public IInputPeer Peer { get; set; } = null!;
    public int? TopMsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TopMsgId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (TopMsgId is not null)
        {
            writer.WriteInt32(TopMsgId.Value);
        }
    }
}

public sealed class MessagesSetBotGuestChatResultFunc : ITLMethod<IInputBotInlineMessageID>
{
    public uint ConstructorId => 0xb8f106e3u;
    public long QueryId { get; set; }
    public IInputBotInlineResult Result { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(QueryId);
        Result.Write(writer);
    }
}

public sealed class MessagesDeleteParticipantReactionsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xa0b80cf8u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        Participant.Write(writer);
    }
}

public sealed class MessagesDeleteParticipantReactionFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xe3b7f82cu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public IInputPeer Participant { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        Participant.Write(writer);
    }
}

public sealed class MessagesGetPersonalChannelHistoryFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x55fb0996u;
    public IInputUser UserId { get; set; } = null!;
    public int Limit { get; set; }
    public int MaxId { get; set; }
    public int MinId { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        writer.WriteInt32(Limit);
        writer.WriteInt32(MaxId);
        writer.WriteInt32(MinId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesGetRichMessageFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0x501569cfu;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Id);
    }
}

public sealed class MessagesTranslateRichMessageFunc : ITLMethod<IMessagesTranslatedRichMessage>
{
    public uint ConstructorId => 0x0fa72139u;
    public IInputPeer? Peer { get; set; }
    public List<int>? Id { get; set; }
    public List<IInputRichMessage>? Text { get; set; }
    public string ToLang { get; set; } = string.Empty;
    public string? Tone { get; set; }
    public string? Ref { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Peer is not null) flags |= 1 << 0;
        if (Id is not null) flags |= 1 << 0;
        if (Text is not null) flags |= 1 << 1;
        if (Tone is not null) flags |= 1 << 2;
        if (Ref is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        if (Id is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Id.Count);
            foreach (var item_0 in Id)
            {
                writer.WriteInt32(item_0);
            }
        }
        if (Text is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Text.Count);
            foreach (var item_0 in Text)
            {
                item_0.Write(writer);
            }
        }
        writer.WriteString(ToLang);
        if (Tone is not null)
        {
            writer.WriteString(Tone);
        }
        if (Ref is not null)
        {
            writer.WriteString(Ref);
        }
    }
}

public sealed class MessagesComposeRichMessageWithAIFunc : ITLMethod<IMessagesComposedRichMessageWithAI>
{
    public uint ConstructorId => 0x8d7ae6afu;
    public bool Proofread { get; set; }
    public bool Emojify { get; set; }
    public IInputRichMessage? Text { get; set; }
    public string? TranslateToLang { get; set; }
    public IInputAiComposeTone? Tone { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Proofread) flags |= 1 << 0;
        if (Emojify) flags |= 1 << 3;
        if (Text is not null) flags |= 1 << 4;
        if (TranslateToLang is not null) flags |= 1 << 1;
        if (Tone is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        if (Text is not null)
        {
            Text.Write(writer);
        }
        if (TranslateToLang is not null)
        {
            writer.WriteString(TranslateToLang);
        }
        if (Tone is not null)
        {
            Tone.Write(writer);
        }
    }
}

public sealed class MessagesRequestChatJoinWebViewFunc : ITLMethod<IWebViewResult>
{
    public uint ConstructorId => 0xba9ee679u;
    public long QueryId { get; set; }
    public IDataJSON? ThemeParams { get; set; }
    public string Platform { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ThemeParams is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(QueryId);
        if (ThemeParams is not null)
        {
            ThemeParams.Write(writer);
        }
        writer.WriteString(Platform);
    }
}

public sealed class MessagesSetShareThemeFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x698a9b1au;
    public IInputPeer Peer { get; set; } = null!;
    public IShareTheme Theme { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        Theme.Write(writer);
    }
}

public sealed class MessagesGetShareThemeBackdropsFunc : ITLMethod<IShareThemeBackdrops>
{
    public uint ConstructorId => 0xf4599ef2u;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class MessagesGetBotWidgetQueryAnswerFunc : ITLMethod<IMessagesBotWidgetQueryAnswer>
{
    public uint ConstructorId => 0x5c550579u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public IWidgetQueryType QueryType { get; set; } = null!;
    public byte[] Data { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        QueryType.Write(writer);
        writer.WriteBytes(Data);
    }
}

public sealed class MessagesSetBotWidgetQueryAnswerFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf8cdec6au;
    public long QueryId { get; set; }
    public string? Result { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Result is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(QueryId);
        if (Result is not null)
        {
            writer.WriteString(Result);
        }
    }
}

public sealed class MessagesEditMessageWidgetDataFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf624bc1eu;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public string? PublicData { get; set; }
    public string? ChatData { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (PublicData is not null) flags |= 1 << 0;
        if (ChatData is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        if (PublicData is not null)
        {
            writer.WriteString(PublicData);
        }
        if (ChatData is not null)
        {
            writer.WriteString(ChatData);
        }
    }
}

public sealed class MessagesEditInlineBotMessageWidgetDataFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x6396ce2bu;
    public IInputBotInlineMessageID Id { get; set; } = null!;
    public string? PublicData { get; set; }
    public string? ChatData { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (PublicData is not null) flags |= 1 << 0;
        if (ChatData is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Id.Write(writer);
        if (PublicData is not null)
        {
            writer.WriteString(PublicData);
        }
        if (ChatData is not null)
        {
            writer.WriteString(ChatData);
        }
    }
}

public sealed class MessagesEditWidgetDataFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xeac343c0u;
    public long WidgetId { get; set; }
    public string PublicData { get; set; } = string.Empty;
    public int? CacheTime { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (CacheTime is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(WidgetId);
        writer.WriteString(PublicData);
        if (CacheTime is not null)
        {
            writer.WriteInt32(CacheTime.Value);
        }
    }
}

public sealed class MessagesGetWidgetPublicDataFunc : ITLMethod<IMessagesWidgetPublicData>
{
    public uint ConstructorId => 0x6fc53181u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteInt64(Hash);
    }
}

public sealed class MessagesTranscribeAudioFileFunc : ITLMethod<IMessagesTranscribedAudio>
{
    public uint ConstructorId => 0x072d2ef7u;
    public IInputFile File { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        File.Write(writer);
    }
}

public sealed class MessagesGetTranscriptionLangsFunc : ITLMethod<List<string>>
{
    public uint ConstructorId => 0xba6cd9aau;
    public IInputPeer? Peer { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Peer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
    }
}

public sealed class MessagesInviteUsersToBotFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1db7effbu;
    public IInputUser Bot { get; set; } = null!;
    public List<IInputUser> Users { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Users.Count);
        foreach (var item_0 in Users)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesGetTranscriptionModelsFunc : ITLMethod<List<ITranscriptionModel>>
{
    public uint ConstructorId => 0x081f6321u;
    public int Version { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Version);
    }
}

public sealed class MessagesReportFeedEventsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xe4a2d5d0u;
    public List<IInputFeedEvent> Events { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Events.Count);
        foreach (var item_0 in Events)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class MessagesReportNotSpamFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xcbc097bbu;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class MessagesGetVoipModelsFunc : ITLMethod<List<IVoipModel>>
{
    public uint ConstructorId => 0x208de40bu;
    public int Version { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Version);
    }
}

public sealed class UpdatesGetStateFunc : ITLMethod<IUpdatesState>
{
    public uint ConstructorId => 0xedd4882au;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class UpdatesGetDifferenceFunc : ITLMethod<IUpdatesDifference>
{
    public uint ConstructorId => 0x19c2f763u;
    public int Pts { get; set; }
    public int? PtsLimit { get; set; }
    public int? PtsTotalLimit { get; set; }
    public int Date { get; set; }
    public int Qts { get; set; }
    public int? QtsLimit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (PtsLimit is not null) flags |= 1 << 1;
        if (PtsTotalLimit is not null) flags |= 1 << 0;
        if (QtsLimit is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteInt32(Pts);
        if (PtsLimit is not null)
        {
            writer.WriteInt32(PtsLimit.Value);
        }
        if (PtsTotalLimit is not null)
        {
            writer.WriteInt32(PtsTotalLimit.Value);
        }
        writer.WriteInt32(Date);
        writer.WriteInt32(Qts);
        if (QtsLimit is not null)
        {
            writer.WriteInt32(QtsLimit.Value);
        }
    }
}

public sealed class UpdatesGetChannelDifferenceFunc : ITLMethod<IUpdatesChannelDifference>
{
    public uint ConstructorId => 0x03173d78u;
    public bool Force { get; set; }
    public IInputChannel Channel { get; set; } = null!;
    public IChannelMessagesFilter Filter { get; set; } = null!;
    public int Pts { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Force) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
        Filter.Write(writer);
        writer.WriteInt32(Pts);
        writer.WriteInt32(Limit);
    }
}

public sealed class PhotosUpdateProfilePhotoFunc : ITLMethod<IPhotosPhoto>
{
    public uint ConstructorId => 0x09e82039u;
    public bool Fallback { get; set; }
    public IInputUser? Bot { get; set; }
    public IInputPhoto Id { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Fallback) flags |= 1 << 0;
        if (Bot is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        if (Bot is not null)
        {
            Bot.Write(writer);
        }
        Id.Write(writer);
    }
}

public sealed class PhotosUploadProfilePhotoFunc : ITLMethod<IPhotosPhoto>
{
    public uint ConstructorId => 0x0388a3b5u;
    public bool Fallback { get; set; }
    public IInputUser? Bot { get; set; }
    public IInputFile? File { get; set; }
    public IInputFile? Video { get; set; }
    public double? VideoStartTs { get; set; }
    public IVideoSize? VideoEmojiMarkup { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Fallback) flags |= 1 << 3;
        if (Bot is not null) flags |= 1 << 5;
        if (File is not null) flags |= 1 << 0;
        if (Video is not null) flags |= 1 << 1;
        if (VideoStartTs is not null) flags |= 1 << 2;
        if (VideoEmojiMarkup is not null) flags |= 1 << 4;
        writer.WriteInt32(flags);
        if (Bot is not null)
        {
            Bot.Write(writer);
        }
        if (File is not null)
        {
            File.Write(writer);
        }
        if (Video is not null)
        {
            Video.Write(writer);
        }
        if (VideoStartTs is not null)
        {
            writer.WriteDouble(VideoStartTs.Value);
        }
        if (VideoEmojiMarkup is not null)
        {
            VideoEmojiMarkup.Write(writer);
        }
    }
}

public sealed class PhotosDeletePhotosFunc : ITLMethod<List<long>>
{
    public uint ConstructorId => 0x87cf7f2fu;
    public List<IInputPhoto> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class PhotosGetUserPhotosFunc : ITLMethod<IPhotosPhotos>
{
    public uint ConstructorId => 0x91cd32a8u;
    public IInputUser UserId { get; set; } = null!;
    public int Offset { get; set; }
    public long MaxId { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        writer.WriteInt32(Offset);
        writer.WriteInt64(MaxId);
        writer.WriteInt32(Limit);
    }
}

public sealed class PhotosUploadContactProfilePhotoFunc : ITLMethod<IPhotosPhoto>
{
    public uint ConstructorId => 0xe14c4a71u;
    public bool Suggest { get; set; }
    public bool Save { get; set; }
    public IInputUser UserId { get; set; } = null!;
    public IInputFile? File { get; set; }
    public IInputFile? Video { get; set; }
    public double? VideoStartTs { get; set; }
    public IVideoSize? VideoEmojiMarkup { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Suggest) flags |= 1 << 3;
        if (Save) flags |= 1 << 4;
        if (File is not null) flags |= 1 << 0;
        if (Video is not null) flags |= 1 << 1;
        if (VideoStartTs is not null) flags |= 1 << 2;
        if (VideoEmojiMarkup is not null) flags |= 1 << 5;
        writer.WriteInt32(flags);
        UserId.Write(writer);
        if (File is not null)
        {
            File.Write(writer);
        }
        if (Video is not null)
        {
            Video.Write(writer);
        }
        if (VideoStartTs is not null)
        {
            writer.WriteDouble(VideoStartTs.Value);
        }
        if (VideoEmojiMarkup is not null)
        {
            VideoEmojiMarkup.Write(writer);
        }
    }
}

public sealed class UploadSaveFilePartFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb304a621u;
    public long FileId { get; set; }
    public int FilePart { get; set; }
    public byte[] Bytes { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(FileId);
        writer.WriteInt32(FilePart);
        writer.WriteBytes(Bytes);
    }
}

public sealed class UploadGetFileFunc : ITLMethod<IUploadFile>
{
    public uint ConstructorId => 0xbe5335beu;
    public bool Precise { get; set; }
    public bool CdnSupported { get; set; }
    public IInputFileLocation Location { get; set; } = null!;
    public long Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Precise) flags |= 1 << 0;
        if (CdnSupported) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Location.Write(writer);
        writer.WriteInt64(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class UploadSaveBigFilePartFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xde7b673du;
    public long FileId { get; set; }
    public int FilePart { get; set; }
    public int FileTotalParts { get; set; }
    public byte[] Bytes { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(FileId);
        writer.WriteInt32(FilePart);
        writer.WriteInt32(FileTotalParts);
        writer.WriteBytes(Bytes);
    }
}

public sealed class UploadGetWebFileFunc : ITLMethod<IUploadWebFile>
{
    public uint ConstructorId => 0x24e6818du;
    public IInputWebFileLocation Location { get; set; } = null!;
    public int Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Location.Write(writer);
        writer.WriteInt32(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class UploadGetCdnFileFunc : ITLMethod<IUploadCdnFile>
{
    public uint ConstructorId => 0x395f69dau;
    public byte[] FileToken { get; set; } = [];
    public long Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBytes(FileToken);
        writer.WriteInt64(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class UploadReuploadCdnFileFunc : ITLMethod<List<IFileHash>>
{
    public uint ConstructorId => 0x9b2754a8u;
    public byte[] FileToken { get; set; } = [];
    public byte[] RequestToken { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBytes(FileToken);
        writer.WriteBytes(RequestToken);
    }
}

public sealed class UploadGetCdnFileHashesFunc : ITLMethod<List<IFileHash>>
{
    public uint ConstructorId => 0x91dc3f31u;
    public byte[] FileToken { get; set; } = [];
    public long Offset { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBytes(FileToken);
        writer.WriteInt64(Offset);
    }
}

public sealed class UploadGetFileHashesFunc : ITLMethod<List<IFileHash>>
{
    public uint ConstructorId => 0x9156982au;
    public IInputFileLocation Location { get; set; } = null!;
    public long Offset { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Location.Write(writer);
        writer.WriteInt64(Offset);
    }
}

public sealed class HelpGetConfigFunc : ITLMethod<IConfig>
{
    public uint ConstructorId => 0xc4f9186bu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class HelpGetNearestDcFunc : ITLMethod<INearestDc>
{
    public uint ConstructorId => 0x1fb33026u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class HelpGetAppUpdateFunc : ITLMethod<IHelpAppUpdate>
{
    public uint ConstructorId => 0x522d5a7du;
    public string Source { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Source);
    }
}

public sealed class HelpGetInviteTextFunc : ITLMethod<IHelpInviteText>
{
    public uint ConstructorId => 0x4d392343u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class HelpGetSupportFunc : ITLMethod<IHelpSupport>
{
    public uint ConstructorId => 0x9cdf08cdu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class HelpSetBotUpdatesStatusFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xec22cfcdu;
    public int PendingUpdatesCount { get; set; }
    public string Message { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(PendingUpdatesCount);
        writer.WriteString(Message);
    }
}

public sealed class HelpGetCdnConfigFunc : ITLMethod<ICdnConfig>
{
    public uint ConstructorId => 0x52029342u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class HelpGetRecentMeUrlsFunc : ITLMethod<IHelpRecentMeUrls>
{
    public uint ConstructorId => 0x3dc0f114u;
    public string Referer { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Referer);
    }
}

public sealed class HelpGetTermsOfServiceUpdateFunc : ITLMethod<IHelpTermsOfServiceUpdate>
{
    public uint ConstructorId => 0x2ca51fd1u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class HelpAcceptTermsOfServiceFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xee72f79au;
    public IDataJSON Id { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
    }
}

public sealed class HelpGetDeepLinkInfoFunc : ITLMethod<IHelpDeepLinkInfo>
{
    public uint ConstructorId => 0x3fedc75fu;
    public string Path { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Path);
    }
}

public sealed class HelpGetAppConfigFunc : ITLMethod<IHelpAppConfig>
{
    public uint ConstructorId => 0x61e3f854u;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class HelpSaveAppLogFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x6f02f748u;
    public List<IInputAppEvent> Events { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Events.Count);
        foreach (var item_0 in Events)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class HelpGetPassportConfigFunc : ITLMethod<IHelpPassportConfig>
{
    public uint ConstructorId => 0xc661ad08u;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class HelpGetSupportNameFunc : ITLMethod<IHelpSupportName>
{
    public uint ConstructorId => 0xd360e72cu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class HelpGetUserInfoFunc : ITLMethod<IHelpUserInfo>
{
    public uint ConstructorId => 0x038a08d3u;
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
    }
}

public sealed class HelpEditUserInfoFunc : ITLMethod<IHelpUserInfo>
{
    public uint ConstructorId => 0x66b91b70u;
    public IInputUser UserId { get; set; } = null!;
    public string Message { get; set; } = string.Empty;
    public List<IMessageEntity> Entities { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        writer.WriteString(Message);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Entities.Count);
        foreach (var item_0 in Entities)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class HelpGetPromoDataFunc : ITLMethod<IHelpPromoData>
{
    public uint ConstructorId => 0xc0977421u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class HelpHidePromoDataFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1e251c95u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class HelpDismissSuggestionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf50dbaa1u;
    public IInputPeer Peer { get; set; } = null!;
    public string Suggestion { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteString(Suggestion);
    }
}

public sealed class HelpGetCountriesListFunc : ITLMethod<IHelpCountriesList>
{
    public uint ConstructorId => 0x735787a8u;
    public string LangCode { get; set; } = string.Empty;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(LangCode);
        writer.WriteInt32(Hash);
    }
}

public sealed class HelpGetPremiumPromoFunc : ITLMethod<IHelpPremiumPromo>
{
    public uint ConstructorId => 0xb81b93d4u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class HelpGetPeerColorsFunc : ITLMethod<IHelpPeerColors>
{
    public uint ConstructorId => 0xda80f42fu;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class HelpGetPeerProfileColorsFunc : ITLMethod<IHelpPeerColors>
{
    public uint ConstructorId => 0xabcfa9fdu;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class HelpGetTimezonesListFunc : ITLMethod<IHelpTimezonesList>
{
    public uint ConstructorId => 0x49b30240u;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class ChannelsReadHistoryFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xcc104937u;
    public IInputChannel Channel { get; set; } = null!;
    public int MaxId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteInt32(MaxId);
    }
}

public sealed class ChannelsDeleteMessagesFunc : ITLMethod<IMessagesAffectedMessages>
{
    public uint ConstructorId => 0x84c1fd4eu;
    public IInputChannel Channel { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class ChannelsReportSpamFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf44a8315u;
    public IInputChannel Channel { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        Participant.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class ChannelsGetMessagesFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0xad8c9a23u;
    public IInputChannel Channel { get; set; } = null!;
    public List<IInputMessage> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class ChannelsGetParticipantsFunc : ITLMethod<IChannelsChannelParticipants>
{
    public uint ConstructorId => 0x77ced9d0u;
    public IInputChannel Channel { get; set; } = null!;
    public IChannelParticipantsFilter Filter { get; set; } = null!;
    public int Offset { get; set; }
    public int Limit { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        Filter.Write(writer);
        writer.WriteInt32(Offset);
        writer.WriteInt32(Limit);
        writer.WriteInt64(Hash);
    }
}

public sealed class ChannelsGetParticipantFunc : ITLMethod<IChannelsChannelParticipant>
{
    public uint ConstructorId => 0xa0ab6cc6u;
    public IInputChannel Channel { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        Participant.Write(writer);
    }
}

public sealed class ChannelsGetChannelsFunc : ITLMethod<IMessagesChats>
{
    public uint ConstructorId => 0x0a7f6bbbu;
    public List<IInputChannel> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class ChannelsGetFullChannelFunc : ITLMethod<IMessagesChatFull>
{
    public uint ConstructorId => 0x08736a09u;
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
    }
}

public sealed class ChannelsCreateChannelFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x91006707u;
    public bool Broadcast { get; set; }
    public bool Megagroup { get; set; }
    public bool ForImport { get; set; }
    public bool Forum { get; set; }
    public string Title { get; set; } = string.Empty;
    public string About { get; set; } = string.Empty;
    public IInputGeoPoint? GeoPoint { get; set; }
    public string? Address { get; set; }
    public int? TtlPeriod { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Broadcast) flags |= 1 << 0;
        if (Megagroup) flags |= 1 << 1;
        if (ForImport) flags |= 1 << 3;
        if (Forum) flags |= 1 << 5;
        if (GeoPoint is not null) flags |= 1 << 2;
        if (Address is not null) flags |= 1 << 2;
        if (TtlPeriod is not null) flags |= 1 << 4;
        writer.WriteInt32(flags);
        writer.WriteString(Title);
        writer.WriteString(About);
        if (GeoPoint is not null)
        {
            GeoPoint.Write(writer);
        }
        if (Address is not null)
        {
            writer.WriteString(Address);
        }
        if (TtlPeriod is not null)
        {
            writer.WriteInt32(TtlPeriod.Value);
        }
    }
}

public sealed class ChannelsEditAdminFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x9a98ad68u;
    public IInputChannel Channel { get; set; } = null!;
    public IInputUser UserId { get; set; } = null!;
    public IChatAdminRights AdminRights { get; set; } = null!;
    public string? Rank { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Rank is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
        UserId.Write(writer);
        AdminRights.Write(writer);
        if (Rank is not null)
        {
            writer.WriteString(Rank);
        }
    }
}

public sealed class ChannelsEditTitleFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x566decd0u;
    public IInputChannel Channel { get; set; } = null!;
    public string Title { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteString(Title);
    }
}

public sealed class ChannelsEditPhotoFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf12e57c9u;
    public IInputChannel Channel { get; set; } = null!;
    public IInputChatPhoto Photo { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        Photo.Write(writer);
    }
}

public sealed class ChannelsCheckUsernameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x10e6bd2cu;
    public IInputChannel Channel { get; set; } = null!;
    public string Username { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteString(Username);
    }
}

public sealed class ChannelsUpdateUsernameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x3514b3deu;
    public IInputChannel Channel { get; set; } = null!;
    public string Username { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteString(Username);
    }
}

public sealed class ChannelsJoinChannelFunc : ITLMethod<IMessagesChatInviteJoinResult>
{
    public uint ConstructorId => 0x416cb50cu;
    public bool ForNews { get; set; }
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ForNews) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
    }
}

public sealed class ChannelsLeaveChannelFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf836aa95u;
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
    }
}

public sealed class ChannelsInviteToChannelFunc : ITLMethod<IMessagesInvitedUsers>
{
    public uint ConstructorId => 0xc9e33d54u;
    public IInputChannel Channel { get; set; } = null!;
    public List<IInputUser> Users { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Users.Count);
        foreach (var item_0 in Users)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class ChannelsDeleteChannelFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xc0111fe3u;
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
    }
}

public sealed class ChannelsExportMessageLinkFunc : ITLMethod<IExportedMessageLink>
{
    public uint ConstructorId => 0xe63fadebu;
    public bool Grouped { get; set; }
    public bool Thread { get; set; }
    public IInputChannel Channel { get; set; } = null!;
    public int Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Grouped) flags |= 1 << 0;
        if (Thread) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Channel.Write(writer);
        writer.WriteInt32(Id);
    }
}

public sealed class ChannelsToggleSignaturesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x418d549cu;
    public bool SignaturesEnabled { get; set; }
    public bool ProfilesEnabled { get; set; }
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (SignaturesEnabled) flags |= 1 << 0;
        if (ProfilesEnabled) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Channel.Write(writer);
    }
}

public sealed class ChannelsGetAdminedPublicChannelsFunc : ITLMethod<IMessagesChats>
{
    public uint ConstructorId => 0xf8b036afu;
    public bool ByLocation { get; set; }
    public bool CheckLimit { get; set; }
    public bool ForPersonal { get; set; }
    public bool ForCommunityPeer { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ByLocation) flags |= 1 << 0;
        if (CheckLimit) flags |= 1 << 1;
        if (ForPersonal) flags |= 1 << 2;
        if (ForCommunityPeer) flags |= 1 << 3;
        writer.WriteInt32(flags);
    }
}

public sealed class ChannelsEditBannedFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x96e6cd81u;
    public IInputChannel Channel { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;
    public IChatBannedRights BannedRights { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        Participant.Write(writer);
        BannedRights.Write(writer);
    }
}

public sealed class ChannelsGetAdminLogFunc : ITLMethod<IChannelsAdminLogResults>
{
    public uint ConstructorId => 0x33ddf480u;
    public IInputChannel Channel { get; set; } = null!;
    public string Q { get; set; } = string.Empty;
    public IChannelAdminLogEventsFilter? EventsFilter { get; set; }
    public List<IInputUser>? Admins { get; set; }
    public long MaxId { get; set; }
    public long MinId { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (EventsFilter is not null) flags |= 1 << 0;
        if (Admins is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Channel.Write(writer);
        writer.WriteString(Q);
        if (EventsFilter is not null)
        {
            EventsFilter.Write(writer);
        }
        if (Admins is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Admins.Count);
            foreach (var item_0 in Admins)
            {
                item_0.Write(writer);
            }
        }
        writer.WriteInt64(MaxId);
        writer.WriteInt64(MinId);
        writer.WriteInt32(Limit);
    }
}

public sealed class ChannelsSetStickersFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xea8ca4f9u;
    public IInputChannel Channel { get; set; } = null!;
    public IInputStickerSet Stickerset { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        Stickerset.Write(writer);
    }
}

public sealed class ChannelsReadMessageContentsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xeab5dc38u;
    public IInputChannel Channel { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class ChannelsDeleteHistoryFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x9baa9647u;
    public bool ForEveryone { get; set; }
    public IInputChannel Channel { get; set; } = null!;
    public int MaxId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ForEveryone) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
        writer.WriteInt32(MaxId);
    }
}

public sealed class ChannelsTogglePreHistoryHiddenFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xeabbb94cu;
    public IInputChannel Channel { get; set; } = null!;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(Enabled);
    }
}

public sealed class ChannelsGetLeftChannelsFunc : ITLMethod<IMessagesChats>
{
    public uint ConstructorId => 0x8341ecc0u;
    public int Offset { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Offset);
    }
}

public sealed class ChannelsGetGroupsForDiscussionFunc : ITLMethod<IMessagesChats>
{
    public uint ConstructorId => 0xf5dad378u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class ChannelsSetDiscussionGroupFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x40582bb2u;
    public IInputChannel Broadcast { get; set; } = null!;
    public IInputChannel Group { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Broadcast.Write(writer);
        Group.Write(writer);
    }
}

public sealed class ChannelsEditLocationFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x58e63f6du;
    public IInputChannel Channel { get; set; } = null!;
    public IInputGeoPoint GeoPoint { get; set; } = null!;
    public string Address { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        GeoPoint.Write(writer);
        writer.WriteString(Address);
    }
}

public sealed class ChannelsToggleSlowModeFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xedd49ef0u;
    public IInputChannel Channel { get; set; } = null!;
    public int Seconds { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteInt32(Seconds);
    }
}

public sealed class ChannelsGetInactiveChannelsFunc : ITLMethod<IMessagesInactiveChats>
{
    public uint ConstructorId => 0x11e831eeu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class ChannelsConvertToGigagroupFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x0b290c69u;
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
    }
}

public sealed class ChannelsGetSendAsFunc : ITLMethod<IChannelsSendAsPeers>
{
    public uint ConstructorId => 0xe785a43fu;
    public bool ForPaidReactions { get; set; }
    public bool ForLiveStories { get; set; }
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ForPaidReactions) flags |= 1 << 0;
        if (ForLiveStories) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
    }
}

public sealed class ChannelsDeleteParticipantHistoryFunc : ITLMethod<IMessagesAffectedHistory>
{
    public uint ConstructorId => 0x367544dbu;
    public IInputChannel Channel { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        Participant.Write(writer);
    }
}

public sealed class ChannelsToggleJoinToSendFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xe4cb9580u;
    public IInputChannel Channel { get; set; } = null!;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(Enabled);
    }
}

public sealed class ChannelsToggleJoinRequestFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x0ecc2618u;
    public bool ApplyToInvites { get; set; }
    public IInputChannel Channel { get; set; } = null!;
    public bool Enabled { get; set; }
    public IInputUser? GuardBot { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ApplyToInvites) flags |= 1 << 1;
        if (GuardBot is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
        writer.WriteBool(Enabled);
        if (GuardBot is not null)
        {
            GuardBot.Write(writer);
        }
    }
}

public sealed class ChannelsReorderUsernamesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb45ced1du;
    public IInputChannel Channel { get; set; } = null!;
    public List<string> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class ChannelsToggleUsernameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x50f24105u;
    public IInputChannel Channel { get; set; } = null!;
    public string Username { get; set; } = string.Empty;
    public bool Active { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteString(Username);
        writer.WriteBool(Active);
    }
}

public sealed class ChannelsDeactivateAllUsernamesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x0a245dd3u;
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
    }
}

public sealed class ChannelsToggleForumFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xa2952b54u;
    public IInputChannel Channel { get; set; } = null!;
    public bool Enabled { get; set; }
    public bool Tabs { get; set; }
    public bool Sidebar { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(Enabled);
        writer.WriteBool(Tabs);
        writer.WriteBool(Sidebar);
    }
}

public sealed class ChannelsToggleAntiSpamFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x68f3e4ebu;
    public IInputChannel Channel { get; set; } = null!;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(Enabled);
    }
}

public sealed class ChannelsReportAntiSpamFalsePositiveFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xa850a693u;
    public IInputChannel Channel { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class ChannelsToggleParticipantsHiddenFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x6a6e7854u;
    public IInputChannel Channel { get; set; } = null!;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(Enabled);
    }
}

public sealed class ChannelsUpdateColorFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd8aa3671u;
    public bool ForProfile { get; set; }
    public IInputChannel Channel { get; set; } = null!;
    public int? Color { get; set; }
    public long? BackgroundEmojiId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ForProfile) flags |= 1 << 1;
        if (Color is not null) flags |= 1 << 2;
        if (BackgroundEmojiId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
        if (Color is not null)
        {
            writer.WriteInt32(Color.Value);
        }
        if (BackgroundEmojiId is not null)
        {
            writer.WriteInt64(BackgroundEmojiId.Value);
        }
    }
}

public sealed class ChannelsToggleViewForumAsMessagesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x9738bb15u;
    public IInputChannel Channel { get; set; } = null!;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(Enabled);
    }
}

public sealed class ChannelsGetChannelRecommendationsFunc : ITLMethod<IMessagesChats>
{
    public uint ConstructorId => 0x25a71742u;
    public IInputChannel? Channel { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Channel is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Channel is not null)
        {
            Channel.Write(writer);
        }
    }
}

public sealed class ChannelsUpdateEmojiStatusFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf0d3e6a8u;
    public IInputChannel Channel { get; set; } = null!;
    public IEmojiStatus EmojiStatus { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        EmojiStatus.Write(writer);
    }
}

public sealed class ChannelsSetBoostsToUnblockRestrictionsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xad399ceeu;
    public IInputChannel Channel { get; set; } = null!;
    public int Boosts { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteInt32(Boosts);
    }
}

public sealed class ChannelsSetEmojiStickersFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x3cd930b7u;
    public IInputChannel Channel { get; set; } = null!;
    public IInputStickerSet Stickerset { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        Stickerset.Write(writer);
    }
}

public sealed class ChannelsRestrictSponsoredMessagesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x9ae91519u;
    public IInputChannel Channel { get; set; } = null!;
    public bool Restricted { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(Restricted);
    }
}

public sealed class ChannelsSearchPostsFunc : ITLMethod<IMessagesMessages>
{
    public uint ConstructorId => 0xf2c4f24du;
    public string? Hashtag { get; set; }
    public string? Query { get; set; }
    public int OffsetRate { get; set; }
    public IInputPeer OffsetPeer { get; set; } = null!;
    public int OffsetId { get; set; }
    public int Limit { get; set; }
    public long? AllowPaidStars { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Hashtag is not null) flags |= 1 << 0;
        if (Query is not null) flags |= 1 << 1;
        if (AllowPaidStars is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        if (Hashtag is not null)
        {
            writer.WriteString(Hashtag);
        }
        if (Query is not null)
        {
            writer.WriteString(Query);
        }
        writer.WriteInt32(OffsetRate);
        OffsetPeer.Write(writer);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(Limit);
        if (AllowPaidStars is not null)
        {
            writer.WriteInt64(AllowPaidStars.Value);
        }
    }
}

public sealed class ChannelsUpdatePaidMessagesPriceFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x4b12327bu;
    public bool BroadcastMessagesAllowed { get; set; }
    public IInputChannel Channel { get; set; } = null!;
    public long SendPaidMessagesStars { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (BroadcastMessagesAllowed) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
        writer.WriteInt64(SendPaidMessagesStars);
    }
}

public sealed class ChannelsToggleAutotranslationFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x167fc0a1u;
    public IInputChannel Channel { get; set; } = null!;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(Enabled);
    }
}

public sealed class ChannelsGetMessageAuthorFunc : ITLMethod<IUser>
{
    public uint ConstructorId => 0xece2a0e6u;
    public IInputChannel Channel { get; set; } = null!;
    public int Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteInt32(Id);
    }
}

public sealed class ChannelsCheckSearchPostsFloodFunc : ITLMethod<ISearchPostsFlood>
{
    public uint ConstructorId => 0x22567115u;
    public string? Query { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Query is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Query is not null)
        {
            writer.WriteString(Query);
        }
    }
}

public sealed class ChannelsSetMainProfileTabFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x3583fcb1u;
    public IInputChannel Channel { get; set; } = null!;
    public IProfileTab Tab { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        Tab.Write(writer);
    }
}

public sealed class ChannelsEditChannelNewsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd704f985u;
    public IInputChannel Channel { get; set; } = null!;
    public bool News { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(News);
    }
}

public sealed class BotsSendCustomRequestFunc : ITLMethod<IDataJSON>
{
    public uint ConstructorId => 0xaa2769edu;
    public string CustomMethod { get; set; } = string.Empty;
    public IDataJSON Params { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(CustomMethod);
        Params.Write(writer);
    }
}

public sealed class BotsAnswerWebhookJSONQueryFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xe6213f4du;
    public long QueryId { get; set; }
    public IDataJSON Data { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(QueryId);
        Data.Write(writer);
    }
}

public sealed class BotsSetBotCommandsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x0517165au;
    public IBotCommandScope Scope { get; set; } = null!;
    public string LangCode { get; set; } = string.Empty;
    public List<IBotCommand> Commands { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Scope.Write(writer);
        writer.WriteString(LangCode);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Commands.Count);
        foreach (var item_0 in Commands)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class BotsResetBotCommandsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x3d8de0f9u;
    public IBotCommandScope Scope { get; set; } = null!;
    public string LangCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Scope.Write(writer);
        writer.WriteString(LangCode);
    }
}

public sealed class BotsGetBotCommandsFunc : ITLMethod<List<IBotCommand>>
{
    public uint ConstructorId => 0xe34c0dd6u;
    public IBotCommandScope Scope { get; set; } = null!;
    public string LangCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Scope.Write(writer);
        writer.WriteString(LangCode);
    }
}

public sealed class BotsSetBotMenuButtonFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4504d54fu;
    public IInputUser UserId { get; set; } = null!;
    public IBotMenuButton Button { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        Button.Write(writer);
    }
}

public sealed class BotsGetBotMenuButtonFunc : ITLMethod<IBotMenuButton>
{
    public uint ConstructorId => 0x9c60eb28u;
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
    }
}

public sealed class BotsSetBotBroadcastDefaultAdminRightsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x788464e1u;
    public IChatAdminRights AdminRights { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        AdminRights.Write(writer);
    }
}

public sealed class BotsSetBotGroupDefaultAdminRightsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x925ec9eau;
    public IChatAdminRights AdminRights { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        AdminRights.Write(writer);
    }
}

public sealed class BotsSetBotInfoFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb8dc973eu;
    public IInputUser? Bot { get; set; }
    public string LangCode { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? About { get; set; }
    public string? Description { get; set; }
    public IInputPhoto? DescriptionPhoto { get; set; }
    public IInputDocument? DescriptionDocument { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Bot is not null) flags |= 1 << 2;
        if (Name is not null) flags |= 1 << 3;
        if (About is not null) flags |= 1 << 0;
        if (Description is not null) flags |= 1 << 1;
        if (DescriptionPhoto is not null) flags |= 1 << 4;
        if (DescriptionDocument is not null) flags |= 1 << 5;
        writer.WriteInt32(flags);
        if (Bot is not null)
        {
            Bot.Write(writer);
        }
        writer.WriteString(LangCode);
        if (Name is not null)
        {
            writer.WriteString(Name);
        }
        if (About is not null)
        {
            writer.WriteString(About);
        }
        if (Description is not null)
        {
            writer.WriteString(Description);
        }
        if (DescriptionPhoto is not null)
        {
            DescriptionPhoto.Write(writer);
        }
        if (DescriptionDocument is not null)
        {
            DescriptionDocument.Write(writer);
        }
    }
}

public sealed class BotsGetBotInfoFunc : ITLMethod<IBotsBotInfo>
{
    public uint ConstructorId => 0xdcd914fdu;
    public IInputUser? Bot { get; set; }
    public string LangCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Bot is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Bot is not null)
        {
            Bot.Write(writer);
        }
        writer.WriteString(LangCode);
    }
}

public sealed class BotsReorderUsernamesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x9709b1c2u;
    public IInputUser Bot { get; set; } = null!;
    public List<string> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class BotsToggleUsernameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x053ca973u;
    public IInputUser Bot { get; set; } = null!;
    public string Username { get; set; } = string.Empty;
    public bool Active { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(Username);
        writer.WriteBool(Active);
    }
}

public sealed class BotsCanSendMessageFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1359f4e6u;
    public IInputUser Bot { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
    }
}

public sealed class BotsAllowSendMessageFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf132e3efu;
    public IInputUser Bot { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
    }
}

public sealed class BotsInvokeWebViewCustomMethodFunc : ITLMethod<IDataJSON>
{
    public uint ConstructorId => 0x087fc5e7u;
    public IInputUser Bot { get; set; } = null!;
    public string CustomMethod { get; set; } = string.Empty;
    public IDataJSON Params { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(CustomMethod);
        Params.Write(writer);
    }
}

public sealed class BotsGetPopularAppBotsFunc : ITLMethod<IBotsPopularAppBots>
{
    public uint ConstructorId => 0xc2510192u;
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class BotsAddPreviewMediaFunc : ITLMethod<IBotPreviewMedia>
{
    public uint ConstructorId => 0x17aeb75au;
    public IInputUser Bot { get; set; } = null!;
    public string LangCode { get; set; } = string.Empty;
    public IInputMedia Media { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(LangCode);
        Media.Write(writer);
    }
}

public sealed class BotsEditPreviewMediaFunc : ITLMethod<IBotPreviewMedia>
{
    public uint ConstructorId => 0x8525606fu;
    public IInputUser Bot { get; set; } = null!;
    public string LangCode { get; set; } = string.Empty;
    public IInputMedia Media { get; set; } = null!;
    public IInputMedia NewMedia { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(LangCode);
        Media.Write(writer);
        NewMedia.Write(writer);
    }
}

public sealed class BotsDeletePreviewMediaFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x2d0135b3u;
    public IInputUser Bot { get; set; } = null!;
    public string LangCode { get; set; } = string.Empty;
    public List<IInputMedia> Media { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(LangCode);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Media.Count);
        foreach (var item_0 in Media)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class BotsReorderPreviewMediasFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb627f3aau;
    public IInputUser Bot { get; set; } = null!;
    public string LangCode { get; set; } = string.Empty;
    public List<IInputMedia> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(LangCode);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class BotsGetPreviewInfoFunc : ITLMethod<IBotsPreviewInfo>
{
    public uint ConstructorId => 0x423ab3adu;
    public IInputUser Bot { get; set; } = null!;
    public string LangCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(LangCode);
    }
}

public sealed class BotsGetPreviewMediasFunc : ITLMethod<List<IBotPreviewMedia>>
{
    public uint ConstructorId => 0xa2a5594du;
    public IInputUser Bot { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
    }
}

public sealed class BotsUpdateUserEmojiStatusFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xed9f30c5u;
    public IInputUser UserId { get; set; } = null!;
    public IEmojiStatus EmojiStatus { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        EmojiStatus.Write(writer);
    }
}

public sealed class BotsToggleUserEmojiStatusPermissionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x06de6392u;
    public IInputUser Bot { get; set; } = null!;
    public bool Enabled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteBool(Enabled);
    }
}

public sealed class BotsCheckDownloadFileParamsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x50077589u;
    public IInputUser Bot { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(FileName);
        writer.WriteString(Url);
    }
}

public sealed class BotsGetAdminedBotsFunc : ITLMethod<List<IUser>>
{
    public uint ConstructorId => 0xb0711d83u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class BotsUpdateStarRefProgramFunc : ITLMethod<IStarRefProgram>
{
    public uint ConstructorId => 0x778b5ab3u;
    public IInputUser Bot { get; set; } = null!;
    public int CommissionPermille { get; set; }
    public int? DurationMonths { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (DurationMonths is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Bot.Write(writer);
        writer.WriteInt32(CommissionPermille);
        if (DurationMonths is not null)
        {
            writer.WriteInt32(DurationMonths.Value);
        }
    }
}

public sealed class BotsSetCustomVerificationFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xf4946757u;
    public bool Enabled { get; set; }
    public IInputUser? Bot { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public ITextWithEntities? CustomDescription { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Enabled) flags |= 1 << 1;
        if (Bot is not null) flags |= 1 << 0;
        if (CustomDescription is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        if (Bot is not null)
        {
            Bot.Write(writer);
        }
        Peer.Write(writer);
        if (CustomDescription is not null)
        {
            CustomDescription.Write(writer);
        }
    }
}

public sealed class BotsGetBotRecommendationsFunc : ITLMethod<IUsersUsers>
{
    public uint ConstructorId => 0xa1b70815u;
    public IInputUser Bot { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
    }
}

public sealed class BotsCheckUsernameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xe3ac4c61u;
    public bool Additional { get; set; }
    public string Username { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Additional) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Username);
    }
}

public sealed class BotsCreateBotFunc : ITLMethod<IUser>
{
    public uint ConstructorId => 0xe5b17f2bu;
    public bool ViaDeeplink { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public IInputUser ManagerId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ViaDeeplink) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Name);
        writer.WriteString(Username);
        ManagerId.Write(writer);
    }
}

public sealed class BotsExportBotTokenFunc : ITLMethod<IBotsExportedBotToken>
{
    public uint ConstructorId => 0xbd0d99ebu;
    public IInputUser Bot { get; set; } = null!;
    public bool Revoke { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteBool(Revoke);
    }
}

public sealed class BotsRequestWebViewButtonFunc : ITLMethod<IBotsRequestedButton>
{
    public uint ConstructorId => 0x31a2a35eu;
    public IInputUser UserId { get; set; } = null!;
    public IKeyboardButton Button { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        Button.Write(writer);
    }
}

public sealed class BotsGetRequestedWebViewButtonFunc : ITLMethod<IKeyboardButton>
{
    public uint ConstructorId => 0xbf25b7f3u;
    public IInputUser Bot { get; set; } = null!;
    public string WebappReqId { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(WebappReqId);
    }
}

public sealed class BotsGetAccessSettingsFunc : ITLMethod<IBotsAccessSettings>
{
    public uint ConstructorId => 0x213853a3u;
    public IInputUser Bot { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
    }
}

public sealed class BotsEditAccessSettingsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x31813cd8u;
    public bool Restricted { get; set; }
    public IInputUser Bot { get; set; } = null!;
    public List<IInputUser>? AddUsers { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Restricted) flags |= 1 << 0;
        if (AddUsers is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Bot.Write(writer);
        if (AddUsers is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(AddUsers.Count);
            foreach (var item_0 in AddUsers)
            {
                item_0.Write(writer);
            }
        }
    }
}

public sealed class BotsSetJoinChatResultsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xe71a4810u;
    public long QueryId { get; set; }
    public IJoinChatBotResult Result { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(QueryId);
        Result.Write(writer);
    }
}

public sealed class BotsAddUsernameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x3501c08au;
    public IInputUser Bot { get; set; } = null!;
    public string Username { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(Username);
    }
}

public sealed class BotsRemoveUsernameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xc704147du;
    public IInputUser Bot { get; set; } = null!;
    public string Username { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteString(Username);
    }
}

public sealed class BotsSetBotSettingsFunc : ITLMethod<IUser>
{
    public uint ConstructorId => 0x7cc0c0cau;
    public IInputUser? Bot { get; set; }
    public bool? InlineMode { get; set; }
    public string? InlinePlaceholder { get; set; }
    public bool? InlineGeo { get; set; }
    public int? InlineFeedback { get; set; }
    public bool? Nochats { get; set; }
    public bool? ChatHistory { get; set; }
    public bool? Business { get; set; }
    public bool? CanManageBots { get; set; }
    public bool? Guestchat { get; set; }
    public bool? Guard { get; set; }
    public bool? ForumView { get; set; }
    public bool? ForumCanManageTopics { get; set; }
    public bool? ForumSidebar { get; set; }
    public bool? BotToBotCommunicationMode { get; set; }
    public string? CallbackMode { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Bot is not null) flags |= 1 << 0;
        if (InlineMode is not null) flags |= 1 << 1;
        if (InlinePlaceholder is not null) flags |= 1 << 2;
        if (InlineGeo is not null) flags |= 1 << 3;
        if (InlineFeedback is not null) flags |= 1 << 4;
        if (Nochats is not null) flags |= 1 << 5;
        if (ChatHistory is not null) flags |= 1 << 6;
        if (Business is not null) flags |= 1 << 7;
        if (CanManageBots is not null) flags |= 1 << 8;
        if (Guestchat is not null) flags |= 1 << 9;
        if (Guard is not null) flags |= 1 << 10;
        if (ForumView is not null) flags |= 1 << 11;
        if (ForumCanManageTopics is not null) flags |= 1 << 12;
        if (ForumSidebar is not null) flags |= 1 << 13;
        if (BotToBotCommunicationMode is not null) flags |= 1 << 14;
        if (CallbackMode is not null) flags |= 1 << 15;
        writer.WriteInt32(flags);
        if (Bot is not null)
        {
            Bot.Write(writer);
        }
        if (InlineMode is not null)
        {
            writer.WriteBool(InlineMode.Value);
        }
        if (InlinePlaceholder is not null)
        {
            writer.WriteString(InlinePlaceholder);
        }
        if (InlineGeo is not null)
        {
            writer.WriteBool(InlineGeo.Value);
        }
        if (InlineFeedback is not null)
        {
            writer.WriteInt32(InlineFeedback.Value);
        }
        if (Nochats is not null)
        {
            writer.WriteBool(Nochats.Value);
        }
        if (ChatHistory is not null)
        {
            writer.WriteBool(ChatHistory.Value);
        }
        if (Business is not null)
        {
            writer.WriteBool(Business.Value);
        }
        if (CanManageBots is not null)
        {
            writer.WriteBool(CanManageBots.Value);
        }
        if (Guestchat is not null)
        {
            writer.WriteBool(Guestchat.Value);
        }
        if (Guard is not null)
        {
            writer.WriteBool(Guard.Value);
        }
        if (ForumView is not null)
        {
            writer.WriteBool(ForumView.Value);
        }
        if (ForumCanManageTopics is not null)
        {
            writer.WriteBool(ForumCanManageTopics.Value);
        }
        if (ForumSidebar is not null)
        {
            writer.WriteBool(ForumSidebar.Value);
        }
        if (BotToBotCommunicationMode is not null)
        {
            writer.WriteBool(BotToBotCommunicationMode.Value);
        }
        if (CallbackMode is not null)
        {
            writer.WriteString(CallbackMode);
        }
    }
}

public sealed class BotsGetProfileWidgetQueryAnswerFunc : ITLMethod<IMessagesBotWidgetQueryAnswer>
{
    public uint ConstructorId => 0x85748074u;
    public IInputUser Bot { get; set; } = null!;
    public IWidgetQueryType QueryType { get; set; } = null!;
    public byte[] Data { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        QueryType.Write(writer);
        writer.WriteBytes(Data);
    }
}

public sealed class BotsEditProfileWidgetDataFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x35ff9572u;
    public int? CacheTime { get; set; }
    public string PublicData { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (CacheTime is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (CacheTime is not null)
        {
            writer.WriteInt32(CacheTime.Value);
        }
        writer.WriteString(PublicData);
    }
}

public sealed class BotsEditProfileWidgetChatDataFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xfcc22359u;
    public IInputUser UserId { get; set; } = null!;
    public string ChatData { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        writer.WriteString(ChatData);
    }
}

public sealed class BotsGetProfileWidgetPublicDataFunc : ITLMethod<IMessagesWidgetPublicData>
{
    public uint ConstructorId => 0x72a0d773u;
    public IInputUser Bot { get; set; } = null!;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Bot.Write(writer);
        writer.WriteInt64(Hash);
    }
}

public sealed class PaymentsGetPaymentFormFunc : ITLMethod<IPaymentsPaymentForm>
{
    public uint ConstructorId => 0x37148dbbu;
    public IInputInvoice Invoice { get; set; } = null!;
    public IDataJSON? ThemeParams { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ThemeParams is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Invoice.Write(writer);
        if (ThemeParams is not null)
        {
            ThemeParams.Write(writer);
        }
    }
}

public sealed class PaymentsGetPaymentReceiptFunc : ITLMethod<IPaymentsPaymentReceipt>
{
    public uint ConstructorId => 0x2478d1ccu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class PaymentsValidateRequestedInfoFunc : ITLMethod<IPaymentsValidatedRequestedInfo>
{
    public uint ConstructorId => 0xb6c8f12bu;
    public bool Save { get; set; }
    public IInputInvoice Invoice { get; set; } = null!;
    public IPaymentRequestedInfo Info { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Save) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Invoice.Write(writer);
        Info.Write(writer);
    }
}

public sealed class PaymentsSendPaymentFormFunc : ITLMethod<IPaymentsPaymentResult>
{
    public uint ConstructorId => 0x2d03522fu;
    public long FormId { get; set; }
    public IInputInvoice Invoice { get; set; } = null!;
    public string? RequestedInfoId { get; set; }
    public string? ShippingOptionId { get; set; }
    public IInputPaymentCredentials Credentials { get; set; } = null!;
    public long? TipAmount { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (RequestedInfoId is not null) flags |= 1 << 0;
        if (ShippingOptionId is not null) flags |= 1 << 1;
        if (TipAmount is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteInt64(FormId);
        Invoice.Write(writer);
        if (RequestedInfoId is not null)
        {
            writer.WriteString(RequestedInfoId);
        }
        if (ShippingOptionId is not null)
        {
            writer.WriteString(ShippingOptionId);
        }
        Credentials.Write(writer);
        if (TipAmount is not null)
        {
            writer.WriteInt64(TipAmount.Value);
        }
    }
}

public sealed class PaymentsGetSavedInfoFunc : ITLMethod<IPaymentsSavedInfo>
{
    public uint ConstructorId => 0x227d824bu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class PaymentsClearSavedInfoFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xd83d70c1u;
    public bool Credentials { get; set; }
    public bool Info { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Credentials) flags |= 1 << 0;
        if (Info) flags |= 1 << 1;
        writer.WriteInt32(flags);
    }
}

public sealed class PaymentsGetBankCardDataFunc : ITLMethod<IPaymentsBankCardData>
{
    public uint ConstructorId => 0x2e79d779u;
    public string Number { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Number);
    }
}

public sealed class PaymentsExportInvoiceFunc : ITLMethod<IPaymentsExportedInvoice>
{
    public uint ConstructorId => 0x0f91b065u;
    public IInputMedia InvoiceMedia { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        InvoiceMedia.Write(writer);
    }
}

public sealed class PaymentsAssignAppStoreTransactionFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x80ed747du;
    public byte[] Receipt { get; set; } = [];
    public IInputStorePaymentPurpose Purpose { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBytes(Receipt);
        Purpose.Write(writer);
    }
}

public sealed class PaymentsAssignPlayMarketTransactionFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xdffd50d3u;
    public IDataJSON Receipt { get; set; } = null!;
    public IInputStorePaymentPurpose Purpose { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Receipt.Write(writer);
        Purpose.Write(writer);
    }
}

public sealed class PaymentsGetPremiumGiftCodeOptionsFunc : ITLMethod<List<IPremiumGiftCodeOption>>
{
    public uint ConstructorId => 0x2757ba54u;
    public IInputPeer? BoostPeer { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (BoostPeer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (BoostPeer is not null)
        {
            BoostPeer.Write(writer);
        }
    }
}

public sealed class PaymentsCheckGiftCodeFunc : ITLMethod<IPaymentsCheckedGiftCode>
{
    public uint ConstructorId => 0x8e51b4c1u;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
    }
}

public sealed class PaymentsApplyGiftCodeFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf6e26854u;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
    }
}

public sealed class PaymentsGetGiveawayInfoFunc : ITLMethod<IPaymentsGiveawayInfo>
{
    public uint ConstructorId => 0xf4239425u;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class PaymentsLaunchPrepaidGiveawayFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x5ff58f20u;
    public IInputPeer Peer { get; set; } = null!;
    public long GiveawayId { get; set; }
    public IInputStorePaymentPurpose Purpose { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt64(GiveawayId);
        Purpose.Write(writer);
    }
}

public sealed class PaymentsGetStarsTopupOptionsFunc : ITLMethod<List<IStarsTopupOption>>
{
    public uint ConstructorId => 0xc00ec7d3u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class PaymentsGetStarsStatusFunc : ITLMethod<IPaymentsStarsStatus>
{
    public uint ConstructorId => 0x4ea9b3bfu;
    public bool Ton { get; set; }
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Ton) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
    }
}

public sealed class PaymentsGetStarsTransactionsFunc : ITLMethod<IPaymentsStarsStatus>
{
    public uint ConstructorId => 0x69da4557u;
    public bool Inbound { get; set; }
    public bool Outbound { get; set; }
    public bool Ascending { get; set; }
    public bool Ton { get; set; }
    public string? SubscriptionId { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Inbound) flags |= 1 << 0;
        if (Outbound) flags |= 1 << 1;
        if (Ascending) flags |= 1 << 2;
        if (Ton) flags |= 1 << 4;
        if (SubscriptionId is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        if (SubscriptionId is not null)
        {
            writer.WriteString(SubscriptionId);
        }
        Peer.Write(writer);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class PaymentsSendStarsFormFunc : ITLMethod<IPaymentsPaymentResult>
{
    public uint ConstructorId => 0x7998c914u;
    public long FormId { get; set; }
    public IInputInvoice Invoice { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(FormId);
        Invoice.Write(writer);
    }
}

public sealed class PaymentsRefundStarsChargeFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x25ae8f4au;
    public IInputUser UserId { get; set; } = null!;
    public string ChargeId { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        UserId.Write(writer);
        writer.WriteString(ChargeId);
    }
}

public sealed class PaymentsGetStarsRevenueStatsFunc : ITLMethod<IPaymentsStarsRevenueStats>
{
    public uint ConstructorId => 0xd91ffad6u;
    public bool Dark { get; set; }
    public bool Ton { get; set; }
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Dark) flags |= 1 << 0;
        if (Ton) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
    }
}

public sealed class PaymentsGetStarsRevenueWithdrawalUrlFunc : ITLMethod<IPaymentsStarsRevenueWithdrawalUrl>
{
    public uint ConstructorId => 0x2433dc92u;
    public bool Ton { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public long? Amount { get; set; }
    public IInputCheckPasswordSRP Password { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Ton) flags |= 1 << 0;
        if (Amount is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (Amount is not null)
        {
            writer.WriteInt64(Amount.Value);
        }
        Password.Write(writer);
    }
}

public sealed class PaymentsGetStarsRevenueAdsAccountUrlFunc : ITLMethod<IPaymentsStarsRevenueAdsAccountUrl>
{
    public uint ConstructorId => 0xd1d7efc5u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class PaymentsGetStarsTransactionsByIDFunc : ITLMethod<IPaymentsStarsStatus>
{
    public uint ConstructorId => 0x2dca16b8u;
    public bool Ton { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public List<IInputStarsTransaction> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Ton) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class PaymentsGetStarsGiftOptionsFunc : ITLMethod<List<IStarsGiftOption>>
{
    public uint ConstructorId => 0xd3c96bc8u;
    public IInputUser? UserId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (UserId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (UserId is not null)
        {
            UserId.Write(writer);
        }
    }
}

public sealed class PaymentsGetStarsSubscriptionsFunc : ITLMethod<IPaymentsStarsStatus>
{
    public uint ConstructorId => 0x032512c5u;
    public bool MissingBalance { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string Offset { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (MissingBalance) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(Offset);
    }
}

public sealed class PaymentsChangeStarsSubscriptionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xc7770878u;
    public IInputPeer Peer { get; set; } = null!;
    public string SubscriptionId { get; set; } = string.Empty;
    public bool? Canceled { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Canceled is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(SubscriptionId);
        if (Canceled is not null)
        {
            writer.WriteBool(Canceled.Value);
        }
    }
}

public sealed class PaymentsFulfillStarsSubscriptionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xcc5bebb3u;
    public IInputPeer Peer { get; set; } = null!;
    public string SubscriptionId { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteString(SubscriptionId);
    }
}

public sealed class PaymentsGetStarsGiveawayOptionsFunc : ITLMethod<List<IStarsGiveawayOption>>
{
    public uint ConstructorId => 0xbd1efd3eu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class PaymentsGetStarGiftsFunc : ITLMethod<IPaymentsStarGifts>
{
    public uint ConstructorId => 0xc4563590u;
    public int Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Hash);
    }
}

public sealed class PaymentsSaveStarGiftFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x2a2a697cu;
    public bool Unsave { get; set; }
    public IInputSavedStarGift Stargift { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Unsave) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Stargift.Write(writer);
    }
}

public sealed class PaymentsConvertStarGiftFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x74bf076bu;
    public IInputSavedStarGift Stargift { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stargift.Write(writer);
    }
}

public sealed class PaymentsBotCancelStarsSubscriptionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x6dfa0622u;
    public bool Restore { get; set; }
    public IInputUser UserId { get; set; } = null!;
    public string ChargeId { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Restore) flags |= 1 << 0;
        writer.WriteInt32(flags);
        UserId.Write(writer);
        writer.WriteString(ChargeId);
    }
}

public sealed class PaymentsGetConnectedStarRefBotsFunc : ITLMethod<IPaymentsConnectedStarRefBots>
{
    public uint ConstructorId => 0x5869a553u;
    public IInputPeer Peer { get; set; } = null!;
    public int? OffsetDate { get; set; }
    public string? OffsetLink { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (OffsetDate is not null) flags |= 1 << 2;
        if (OffsetLink is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (OffsetDate is not null)
        {
            writer.WriteInt32(OffsetDate.Value);
        }
        if (OffsetLink is not null)
        {
            writer.WriteString(OffsetLink);
        }
        writer.WriteInt32(Limit);
    }
}

public sealed class PaymentsGetConnectedStarRefBotFunc : ITLMethod<IPaymentsConnectedStarRefBots>
{
    public uint ConstructorId => 0xb7d998f0u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser Bot { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        Bot.Write(writer);
    }
}

public sealed class PaymentsGetSuggestedStarRefBotsFunc : ITLMethod<IPaymentsSuggestedStarRefBots>
{
    public uint ConstructorId => 0x0d6b48f7u;
    public bool OrderByRevenue { get; set; }
    public bool OrderByDate { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (OrderByRevenue) flags |= 1 << 0;
        if (OrderByDate) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class PaymentsConnectStarRefBotFunc : ITLMethod<IPaymentsConnectedStarRefBots>
{
    public uint ConstructorId => 0x7ed5348au;
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser Bot { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        Bot.Write(writer);
    }
}

public sealed class PaymentsEditConnectedStarRefBotFunc : ITLMethod<IPaymentsConnectedStarRefBots>
{
    public uint ConstructorId => 0xe4fca4a3u;
    public bool Revoked { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string Link { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Revoked) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(Link);
    }
}

public sealed class PaymentsGetStarGiftUpgradePreviewFunc : ITLMethod<IPaymentsStarGiftUpgradePreview>
{
    public uint ConstructorId => 0x9c9abcb1u;
    public long GiftId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(GiftId);
    }
}

public sealed class PaymentsUpgradeStarGiftFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xaed6e4f5u;
    public bool KeepOriginalDetails { get; set; }
    public IInputSavedStarGift Stargift { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (KeepOriginalDetails) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Stargift.Write(writer);
    }
}

public sealed class PaymentsTransferStarGiftFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x7f18176au;
    public IInputSavedStarGift Stargift { get; set; } = null!;
    public IInputPeer ToId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stargift.Write(writer);
        ToId.Write(writer);
    }
}

public sealed class PaymentsGetUniqueStarGiftFunc : ITLMethod<IPaymentsUniqueStarGift>
{
    public uint ConstructorId => 0xa1974d72u;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
    }
}

public sealed class PaymentsGetSavedStarGiftsFunc : ITLMethod<IPaymentsSavedStarGifts>
{
    public uint ConstructorId => 0xa319e569u;
    public bool ExcludeUnsaved { get; set; }
    public bool ExcludeSaved { get; set; }
    public bool ExcludeUnlimited { get; set; }
    public bool ExcludeUnique { get; set; }
    public bool SortByValue { get; set; }
    public bool ExcludeUpgradable { get; set; }
    public bool ExcludeUnupgradable { get; set; }
    public bool PeerColorAvailable { get; set; }
    public bool ExcludeHosted { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int? CollectionId { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ExcludeUnsaved) flags |= 1 << 0;
        if (ExcludeSaved) flags |= 1 << 1;
        if (ExcludeUnlimited) flags |= 1 << 2;
        if (ExcludeUnique) flags |= 1 << 4;
        if (SortByValue) flags |= 1 << 5;
        if (ExcludeUpgradable) flags |= 1 << 7;
        if (ExcludeUnupgradable) flags |= 1 << 8;
        if (PeerColorAvailable) flags |= 1 << 9;
        if (ExcludeHosted) flags |= 1 << 10;
        if (CollectionId is not null) flags |= 1 << 6;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (CollectionId is not null)
        {
            writer.WriteInt32(CollectionId.Value);
        }
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class PaymentsGetSavedStarGiftFunc : ITLMethod<IPaymentsSavedStarGifts>
{
    public uint ConstructorId => 0xb455a106u;
    public List<IInputSavedStarGift> Stargift { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Stargift.Count);
        foreach (var item_0 in Stargift)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class PaymentsGetStarGiftWithdrawalUrlFunc : ITLMethod<IPaymentsStarGiftWithdrawalUrl>
{
    public uint ConstructorId => 0xc8ca817bu;
    public IInputSavedStarGift Stargift { get; set; } = null!;
    public byte[] TmpPassword { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        writer.WriteInt32(flags);
        Stargift.Write(writer);
        writer.WriteBytes(TmpPassword);
    }
}

public sealed class PaymentsToggleChatStarGiftNotificationsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x60eaefa1u;
    public bool Enabled { get; set; }
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Enabled) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
    }
}

public sealed class PaymentsToggleStarGiftsPinnedToTopFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1513e7b0u;
    public IInputPeer Peer { get; set; } = null!;
    public List<IInputSavedStarGift> Stargift { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Stargift.Count);
        foreach (var item_0 in Stargift)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class PaymentsCanPurchaseStoreFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4fdc5ea7u;
    public IInputStorePaymentPurpose Purpose { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Purpose.Write(writer);
    }
}

public sealed class PaymentsGetResaleStarGiftsFunc : ITLMethod<IPaymentsResaleStarGifts>
{
    public uint ConstructorId => 0x7a5fa236u;
    public bool SortByPrice { get; set; }
    public bool SortByNum { get; set; }
    public bool ForCraft { get; set; }
    public bool StarsOnly { get; set; }
    public bool TonOnly { get; set; }
    public bool FragmentOnly { get; set; }
    public long? AttributesHash { get; set; }
    public long GiftId { get; set; }
    public List<IStarGiftAttributeId>? Attributes { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (SortByPrice) flags |= 1 << 1;
        if (SortByNum) flags |= 1 << 2;
        if (ForCraft) flags |= 1 << 4;
        if (StarsOnly) flags |= 1 << 5;
        if (TonOnly) flags |= 1 << 6;
        if (FragmentOnly) flags |= 1 << 7;
        if (AttributesHash is not null) flags |= 1 << 0;
        if (Attributes is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        if (AttributesHash is not null)
        {
            writer.WriteInt64(AttributesHash.Value);
        }
        writer.WriteInt64(GiftId);
        if (Attributes is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Attributes.Count);
            foreach (var item_0 in Attributes)
            {
                item_0.Write(writer);
            }
        }
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class PaymentsUpdateStarGiftPriceFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xedbe6ccbu;
    public IInputSavedStarGift Stargift { get; set; } = null!;
    public IStarsAmount ResellAmount { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stargift.Write(writer);
        ResellAmount.Write(writer);
    }
}

public sealed class PaymentsCreateStarGiftCollectionFunc : ITLMethod<IStarGiftCollection>
{
    public uint ConstructorId => 0x1f4a0e87u;
    public IInputPeer Peer { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public List<IInputSavedStarGift> Stargift { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteString(Title);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Stargift.Count);
        foreach (var item_0 in Stargift)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class PaymentsUpdateStarGiftCollectionFunc : ITLMethod<IStarGiftCollection>
{
    public uint ConstructorId => 0x4fddbee7u;
    public IInputPeer Peer { get; set; } = null!;
    public int CollectionId { get; set; }
    public string? Title { get; set; }
    public List<IInputSavedStarGift>? DeleteStargift { get; set; }
    public List<IInputSavedStarGift>? AddStargift { get; set; }
    public List<IInputSavedStarGift>? Order { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Title is not null) flags |= 1 << 0;
        if (DeleteStargift is not null) flags |= 1 << 1;
        if (AddStargift is not null) flags |= 1 << 2;
        if (Order is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(CollectionId);
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
        if (DeleteStargift is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(DeleteStargift.Count);
            foreach (var item_0 in DeleteStargift)
            {
                item_0.Write(writer);
            }
        }
        if (AddStargift is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(AddStargift.Count);
            foreach (var item_0 in AddStargift)
            {
                item_0.Write(writer);
            }
        }
        if (Order is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Order.Count);
            foreach (var item_0 in Order)
            {
                item_0.Write(writer);
            }
        }
    }
}

public sealed class PaymentsReorderStarGiftCollectionsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xc32af4ccu;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class PaymentsDeleteStarGiftCollectionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xad5648e8u;
    public IInputPeer Peer { get; set; } = null!;
    public int CollectionId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(CollectionId);
    }
}

public sealed class PaymentsGetStarGiftCollectionsFunc : ITLMethod<IPaymentsStarGiftCollections>
{
    public uint ConstructorId => 0x981b91ddu;
    public IInputPeer Peer { get; set; } = null!;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt64(Hash);
    }
}

public sealed class PaymentsGetUniqueStarGiftValueInfoFunc : ITLMethod<IPaymentsUniqueStarGiftValueInfo>
{
    public uint ConstructorId => 0x4365af6bu;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
    }
}

public sealed class PaymentsCheckCanSendGiftFunc : ITLMethod<IPaymentsCheckCanSendGiftResult>
{
    public uint ConstructorId => 0xc0c4edc9u;
    public long GiftId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(GiftId);
    }
}

public sealed class PaymentsGetStarGiftAuctionStateFunc : ITLMethod<IPaymentsStarGiftAuctionState>
{
    public uint ConstructorId => 0x5c9ff4d6u;
    public IInputStarGiftAuction Auction { get; set; } = null!;
    public int Version { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Auction.Write(writer);
        writer.WriteInt32(Version);
    }
}

public sealed class PaymentsGetStarGiftAuctionAcquiredGiftsFunc : ITLMethod<IPaymentsStarGiftAuctionAcquiredGifts>
{
    public uint ConstructorId => 0x6ba2cbecu;
    public long GiftId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(GiftId);
    }
}

public sealed class PaymentsGetStarGiftActiveAuctionsFunc : ITLMethod<IPaymentsStarGiftActiveAuctions>
{
    public uint ConstructorId => 0xa5d0514du;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class PaymentsResolveStarGiftOfferFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xe9ce781cu;
    public bool Decline { get; set; }
    public int OfferMsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Decline) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt32(OfferMsgId);
    }
}

public sealed class PaymentsSendStarGiftOfferFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x8fb86b41u;
    public IInputPeer Peer { get; set; } = null!;
    public string Slug { get; set; } = string.Empty;
    public IStarsAmount Price { get; set; } = null!;
    public int Duration { get; set; }
    public long RandomId { get; set; }
    public long? AllowPaidStars { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (AllowPaidStars is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(Slug);
        Price.Write(writer);
        writer.WriteInt32(Duration);
        writer.WriteInt64(RandomId);
        if (AllowPaidStars is not null)
        {
            writer.WriteInt64(AllowPaidStars.Value);
        }
    }
}

public sealed class PaymentsGetStarGiftUpgradeAttributesFunc : ITLMethod<IPaymentsStarGiftUpgradeAttributes>
{
    public uint ConstructorId => 0x6d038b58u;
    public long GiftId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(GiftId);
    }
}

public sealed class PaymentsGetCraftStarGiftsFunc : ITLMethod<IPaymentsSavedStarGifts>
{
    public uint ConstructorId => 0xfd05dd00u;
    public long GiftId { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(GiftId);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class PaymentsCraftStarGiftFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xb0f9684fu;
    public List<IInputSavedStarGift> Stargift { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Stargift.Count);
        foreach (var item_0 in Stargift)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class PaymentsGetCurrencyRatesFunc : ITLMethod<IPaymentsCurrencyRates>
{
    public uint ConstructorId => 0xd35983e8u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class PaymentsGetOnrampProvidersFunc : ITLMethod<List<IOnrampProviderInfo>>
{
    public uint ConstructorId => 0x3f3e00dcu;
    public string? CryptoCurrency { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (CryptoCurrency is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (CryptoCurrency is not null)
        {
            writer.WriteString(CryptoCurrency);
        }
    }
}

public sealed class PaymentsGetOnrampBaseCurrenciesFunc : ITLMethod<List<string>>
{
    public uint ConstructorId => 0x1c8bedf3u;
    public string Provider { get; set; } = string.Empty;
    public string CryptoCurrency { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Provider);
        writer.WriteString(CryptoCurrency);
    }
}

public sealed class PaymentsGetOnrampAvailabilityFunc : ITLMethod<IOnrampAvailability>
{
    public uint ConstructorId => 0x2ec29951u;
    public string Provider { get; set; } = string.Empty;
    public string CryptoCurrency { get; set; } = string.Empty;
    public string? BaseCurrency { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (BaseCurrency is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Provider);
        writer.WriteString(CryptoCurrency);
        if (BaseCurrency is not null)
        {
            writer.WriteString(BaseCurrency);
        }
    }
}

public sealed class PaymentsGetOnrampLimitsFunc : ITLMethod<IOnrampLimits>
{
    public uint ConstructorId => 0x80e851fdu;
    public string Provider { get; set; } = string.Empty;
    public string CryptoCurrency { get; set; } = string.Empty;
    public string BaseCurrency { get; set; } = string.Empty;
    public string? PaymentMethod { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (PaymentMethod is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Provider);
        writer.WriteString(CryptoCurrency);
        writer.WriteString(BaseCurrency);
        if (PaymentMethod is not null)
        {
            writer.WriteString(PaymentMethod);
        }
    }
}

public sealed class PaymentsGetOnrampQuoteFunc : ITLMethod<IOnrampQuote>
{
    public uint ConstructorId => 0xe06645fau;
    public string Provider { get; set; } = string.Empty;
    public string CryptoCurrency { get; set; } = string.Empty;
    public string BaseCurrency { get; set; } = string.Empty;
    public string? BaseAmount { get; set; }
    public string? CryptoAmount { get; set; }
    public string? PaymentMethod { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (BaseAmount is not null) flags |= 1 << 0;
        if (CryptoAmount is not null) flags |= 1 << 1;
        if (PaymentMethod is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteString(Provider);
        writer.WriteString(CryptoCurrency);
        writer.WriteString(BaseCurrency);
        if (BaseAmount is not null)
        {
            writer.WriteString(BaseAmount);
        }
        if (CryptoAmount is not null)
        {
            writer.WriteString(CryptoAmount);
        }
        if (PaymentMethod is not null)
        {
            writer.WriteString(PaymentMethod);
        }
    }
}

public sealed class PaymentsCreateOnrampSessionFunc : ITLMethod<IOnrampSession>
{
    public uint ConstructorId => 0xa2197cf6u;
    public string Provider { get; set; } = string.Empty;
    public string CryptoCurrency { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? PaymentMethod { get; set; }
    public string? BaseCurrency { get; set; }
    public string? BaseAmount { get; set; }
    public string? Memo { get; set; }
    public string? Theme { get; set; }
    public string? SuccessReturnUrl { get; set; }
    public string? FailReturnUrl { get; set; }
    public string? CryptoAmount { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (PaymentMethod is not null) flags |= 1 << 0;
        if (BaseCurrency is not null) flags |= 1 << 1;
        if (BaseAmount is not null) flags |= 1 << 2;
        if (Memo is not null) flags |= 1 << 3;
        if (Theme is not null) flags |= 1 << 4;
        if (SuccessReturnUrl is not null) flags |= 1 << 5;
        if (FailReturnUrl is not null) flags |= 1 << 6;
        if (CryptoAmount is not null) flags |= 1 << 7;
        writer.WriteInt32(flags);
        writer.WriteString(Provider);
        writer.WriteString(CryptoCurrency);
        writer.WriteString(Address);
        if (PaymentMethod is not null)
        {
            writer.WriteString(PaymentMethod);
        }
        if (BaseCurrency is not null)
        {
            writer.WriteString(BaseCurrency);
        }
        if (BaseAmount is not null)
        {
            writer.WriteString(BaseAmount);
        }
        if (Memo is not null)
        {
            writer.WriteString(Memo);
        }
        if (Theme is not null)
        {
            writer.WriteString(Theme);
        }
        if (SuccessReturnUrl is not null)
        {
            writer.WriteString(SuccessReturnUrl);
        }
        if (FailReturnUrl is not null)
        {
            writer.WriteString(FailReturnUrl);
        }
        if (CryptoAmount is not null)
        {
            writer.WriteString(CryptoAmount);
        }
    }
}

public sealed class PaymentsWithdrawStarGiftFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xec2030aeu;
    public bool KeepOnProfile { get; set; }
    public IInputSavedStarGift Stargift { get; set; } = null!;
    public byte[] TmpPassword { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (KeepOnProfile) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Stargift.Write(writer);
        writer.WriteBytes(TmpPassword);
    }
}

public sealed class PaymentsDepositStarGiftFunc : ITLMethod<IPaymentsStarGiftDepositPayload>
{
    public uint ConstructorId => 0xc0a2ea9fu;
    public bool HideSender { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (HideSender) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(Slug);
    }
}

public sealed class PaymentsDisplayStarGiftFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4aa5f0feu;
    public IInputPeer? Peer { get; set; }
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Peer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        writer.WriteString(Slug);
    }
}

public sealed class PaymentsDeleteStarGiftFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x3cdaf8aau;
    public IInputSavedStarGift Stargift { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stargift.Write(writer);
    }
}

public sealed class PaymentsWithdrawStarsRevenueToWalletFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x5717e709u;
    public bool Ton { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public long? Amount { get; set; }
    public byte[] TmpPassword { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Ton) flags |= 1 << 0;
        if (Amount is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (Amount is not null)
        {
            writer.WriteInt64(Amount.Value);
        }
        writer.WriteBytes(TmpPassword);
    }
}

public sealed class PaymentsBuyStarGiftOnchainFunc : ITLMethod<IPaymentsStarGiftOnchainSalePayload>
{
    public uint ConstructorId => 0x5c76a369u;
    public bool ShowName { get; set; }
    public string Slug { get; set; } = string.Empty;
    public long ExpectedAmount { get; set; }
    public IInputPeer? Peer { get; set; }
    public ITextWithEntities? Message { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ShowName) flags |= 1 << 2;
        if (Peer is not null) flags |= 1 << 0;
        if (Message is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteString(Slug);
        writer.WriteInt64(ExpectedAmount);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        if (Message is not null)
        {
            Message.Write(writer);
        }
    }
}

public sealed class PaymentsUpdateStarGiftOnchainPriceFunc : ITLMethod<IPaymentsStarGiftOnchainSalePayload>
{
    public uint ConstructorId => 0xc240e3cfu;
    public string Slug { get; set; } = string.Empty;
    public long Amount { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
        writer.WriteInt64(Amount);
    }
}

public sealed class PaymentsCancelStarGiftOnchainSaleFunc : ITLMethod<IPaymentsStarGiftOnchainSalePayload>
{
    public uint ConstructorId => 0xa24f493au;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
    }
}

public sealed class PaymentsSendStarGiftOnchainOfferFunc : ITLMethod<IPaymentsStarGiftOnchainOfferTx>
{
    public uint ConstructorId => 0xb57d903eu;
    public string Slug { get; set; } = string.Empty;
    public long Amount { get; set; }
    public int Duration { get; set; }
    public long RandomId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
        writer.WriteInt64(Amount);
        writer.WriteInt32(Duration);
        writer.WriteInt64(RandomId);
    }
}

public sealed class PaymentsAcceptStarGiftOnchainOfferFunc : ITLMethod<IPaymentsStarGiftOnchainOfferTx>
{
    public uint ConstructorId => 0xfbba9edeu;
    public int OfferMsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(OfferMsgId);
    }
}

public sealed class PaymentsDeclineStarGiftOnchainOfferFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x5a1186a6u;
    public int OfferMsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(OfferMsgId);
    }
}

public sealed class PaymentsCancelStarGiftOnchainOfferFunc : ITLMethod<IPaymentsStarGiftOnchainOfferTx>
{
    public uint ConstructorId => 0x1c12babcu;
    public int OfferMsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(OfferMsgId);
    }
}

public sealed class PaymentsGetResaleStarGiftsMergedFunc : ITLMethod<IPaymentsResaleStarGifts>
{
    public uint ConstructorId => 0x6d2df2adu;
    public bool SortByPrice { get; set; }
    public bool SortByNum { get; set; }
    public bool SortDesc { get; set; }
    public bool StarsOnly { get; set; }
    public bool TonOnly { get; set; }
    public long? AttributesHash { get; set; }
    public List<long> GiftIds { get; set; } = [];
    public List<IStarGiftAttributeId>? Attributes { get; set; }
    public string? Query { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (SortByPrice) flags |= 1 << 1;
        if (SortByNum) flags |= 1 << 2;
        if (SortDesc) flags |= 1 << 4;
        if (StarsOnly) flags |= 1 << 5;
        if (TonOnly) flags |= 1 << 6;
        if (AttributesHash is not null) flags |= 1 << 0;
        if (Attributes is not null) flags |= 1 << 3;
        if (Query is not null) flags |= 1 << 7;
        writer.WriteInt32(flags);
        if (AttributesHash is not null)
        {
            writer.WriteInt64(AttributesHash.Value);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(GiftIds.Count);
        foreach (var item_0 in GiftIds)
        {
            writer.WriteInt64(item_0);
        }
        if (Attributes is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Attributes.Count);
            foreach (var item_0 in Attributes)
            {
                item_0.Write(writer);
            }
        }
        if (Query is not null)
        {
            writer.WriteString(Query);
        }
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class PaymentsGetUnlistedStarGiftsFunc : ITLMethod<IPaymentsUnlistedStarGifts>
{
    public uint ConstructorId => 0xfb9efc85u;
    public bool Offerable { get; set; }
    public List<long> GiftIds { get; set; } = [];
    public List<IStarGiftAttributeId>? Attributes { get; set; }
    public int? GiftNum { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Offerable) flags |= 1 << 0;
        if (Attributes is not null) flags |= 1 << 1;
        if (GiftNum is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(GiftIds.Count);
        foreach (var item_0 in GiftIds)
        {
            writer.WriteInt64(item_0);
        }
        if (Attributes is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Attributes.Count);
            foreach (var item_0 in Attributes)
            {
                item_0.Write(writer);
            }
        }
        if (GiftNum is not null)
        {
            writer.WriteInt32(GiftNum.Value);
        }
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class StickersCreateStickerSetFunc : ITLMethod<IMessagesStickerSet>
{
    public uint ConstructorId => 0x9021ab67u;
    public bool Masks { get; set; }
    public bool Emojis { get; set; }
    public bool TextColor { get; set; }
    public IInputUser UserId { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public IInputDocument? Thumb { get; set; }
    public List<IInputStickerSetItem> Stickers { get; set; } = [];
    public string? Software { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Masks) flags |= 1 << 0;
        if (Emojis) flags |= 1 << 5;
        if (TextColor) flags |= 1 << 6;
        if (Thumb is not null) flags |= 1 << 2;
        if (Software is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        UserId.Write(writer);
        writer.WriteString(Title);
        writer.WriteString(ShortName);
        if (Thumb is not null)
        {
            Thumb.Write(writer);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Stickers.Count);
        foreach (var item_0 in Stickers)
        {
            item_0.Write(writer);
        }
        if (Software is not null)
        {
            writer.WriteString(Software);
        }
    }
}

public sealed class StickersRemoveStickerFromSetFunc : ITLMethod<IMessagesStickerSet>
{
    public uint ConstructorId => 0xf7760f51u;
    public IInputDocument Sticker { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Sticker.Write(writer);
    }
}

public sealed class StickersChangeStickerPositionFunc : ITLMethod<IMessagesStickerSet>
{
    public uint ConstructorId => 0xffb6d4cau;
    public IInputDocument Sticker { get; set; } = null!;
    public int Position { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Sticker.Write(writer);
        writer.WriteInt32(Position);
    }
}

public sealed class StickersAddStickerToSetFunc : ITLMethod<IMessagesStickerSet>
{
    public uint ConstructorId => 0x8653febeu;
    public IInputStickerSet Stickerset { get; set; } = null!;
    public IInputStickerSetItem Sticker { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stickerset.Write(writer);
        Sticker.Write(writer);
    }
}

public sealed class StickersSetStickerSetThumbFunc : ITLMethod<IMessagesStickerSet>
{
    public uint ConstructorId => 0xa76a5392u;
    public IInputStickerSet Stickerset { get; set; } = null!;
    public IInputDocument? Thumb { get; set; }
    public long? ThumbDocumentId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Thumb is not null) flags |= 1 << 0;
        if (ThumbDocumentId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Stickerset.Write(writer);
        if (Thumb is not null)
        {
            Thumb.Write(writer);
        }
        if (ThumbDocumentId is not null)
        {
            writer.WriteInt64(ThumbDocumentId.Value);
        }
    }
}

public sealed class StickersCheckShortNameFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x284b3639u;
    public string ShortName { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(ShortName);
    }
}

public sealed class StickersSuggestShortNameFunc : ITLMethod<IStickersSuggestedShortName>
{
    public uint ConstructorId => 0x4dafc503u;
    public string Title { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Title);
    }
}

public sealed class StickersChangeStickerFunc : ITLMethod<IMessagesStickerSet>
{
    public uint ConstructorId => 0xf5537ebcu;
    public IInputDocument Sticker { get; set; } = null!;
    public string? Emoji { get; set; }
    public IMaskCoords? MaskCoords { get; set; }
    public string? Keywords { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Emoji is not null) flags |= 1 << 0;
        if (MaskCoords is not null) flags |= 1 << 1;
        if (Keywords is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Sticker.Write(writer);
        if (Emoji is not null)
        {
            writer.WriteString(Emoji);
        }
        if (MaskCoords is not null)
        {
            MaskCoords.Write(writer);
        }
        if (Keywords is not null)
        {
            writer.WriteString(Keywords);
        }
    }
}

public sealed class StickersRenameStickerSetFunc : ITLMethod<IMessagesStickerSet>
{
    public uint ConstructorId => 0x124b1c00u;
    public IInputStickerSet Stickerset { get; set; } = null!;
    public string Title { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stickerset.Write(writer);
        writer.WriteString(Title);
    }
}

public sealed class StickersDeleteStickerSetFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x87704394u;
    public IInputStickerSet Stickerset { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Stickerset.Write(writer);
    }
}

public sealed class StickersReplaceStickerFunc : ITLMethod<IMessagesStickerSet>
{
    public uint ConstructorId => 0x4696459au;
    public IInputDocument Sticker { get; set; } = null!;
    public IInputStickerSetItem NewSticker { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Sticker.Write(writer);
        NewSticker.Write(writer);
    }
}

public sealed class PhoneGetCallConfigFunc : ITLMethod<IDataJSON>
{
    public uint ConstructorId => 0x55451fa9u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class PhoneRequestCallFunc : ITLMethod<IPhonePhoneCall>
{
    public uint ConstructorId => 0x42ff96edu;
    public bool Video { get; set; }
    public IInputUser UserId { get; set; } = null!;
    public int RandomId { get; set; }
    public byte[] GAHash { get; set; } = [];
    public IPhoneCallProtocol Protocol { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Video) flags |= 1 << 0;
        writer.WriteInt32(flags);
        UserId.Write(writer);
        writer.WriteInt32(RandomId);
        writer.WriteBytes(GAHash);
        Protocol.Write(writer);
    }
}

public sealed class PhoneAcceptCallFunc : ITLMethod<IPhonePhoneCall>
{
    public uint ConstructorId => 0x3bd2b4a0u;
    public IInputPhoneCall Peer { get; set; } = null!;
    public byte[] GB { get; set; } = [];
    public IPhoneCallProtocol Protocol { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBytes(GB);
        Protocol.Write(writer);
    }
}

public sealed class PhoneConfirmCallFunc : ITLMethod<IPhonePhoneCall>
{
    public uint ConstructorId => 0x2efe1722u;
    public IInputPhoneCall Peer { get; set; } = null!;
    public byte[] GA { get; set; } = [];
    public long KeyFingerprint { get; set; }
    public IPhoneCallProtocol Protocol { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBytes(GA);
        writer.WriteInt64(KeyFingerprint);
        Protocol.Write(writer);
    }
}

public sealed class PhoneReceivedCallFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x17d54f61u;
    public IInputPhoneCall Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class PhoneDiscardCallFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xb2cbc1c0u;
    public bool Video { get; set; }
    public IInputPhoneCall Peer { get; set; } = null!;
    public int Duration { get; set; }
    public IPhoneCallDiscardReason Reason { get; set; } = null!;
    public long ConnectionId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Video) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Duration);
        Reason.Write(writer);
        writer.WriteInt64(ConnectionId);
    }
}

public sealed class PhoneSetCallRatingFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x59ead627u;
    public bool UserInitiative { get; set; }
    public IInputPhoneCall Peer { get; set; } = null!;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (UserInitiative) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Rating);
        writer.WriteString(Comment);
    }
}

public sealed class PhoneSaveCallDebugFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x277add7eu;
    public IInputPhoneCall Peer { get; set; } = null!;
    public IDataJSON Debug { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        Debug.Write(writer);
    }
}

public sealed class PhoneSendSignalingDataFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xff7a9383u;
    public IInputPhoneCall Peer { get; set; } = null!;
    public byte[] Data { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBytes(Data);
    }
}

public sealed class PhoneCreateGroupCallFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x48cdc6d8u;
    public bool RtmpStream { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int RandomId { get; set; }
    public string? Title { get; set; }
    public int? ScheduleDate { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (RtmpStream) flags |= 1 << 2;
        if (Title is not null) flags |= 1 << 0;
        if (ScheduleDate is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(RandomId);
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
        if (ScheduleDate is not null)
        {
            writer.WriteInt32(ScheduleDate.Value);
        }
    }
}

public sealed class PhoneJoinGroupCallFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x8fb53057u;
    public bool Muted { get; set; }
    public bool VideoStopped { get; set; }
    public IInputGroupCall Call { get; set; } = null!;
    public IInputPeer JoinAs { get; set; } = null!;
    public string? InviteHash { get; set; }
    public byte[]? PublicKey { get; set; }
    public byte[]? Block { get; set; }
    public IDataJSON Params { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Muted) flags |= 1 << 0;
        if (VideoStopped) flags |= 1 << 2;
        if (InviteHash is not null) flags |= 1 << 1;
        if (PublicKey is not null) flags |= 1 << 3;
        if (Block is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        Call.Write(writer);
        JoinAs.Write(writer);
        if (InviteHash is not null)
        {
            writer.WriteString(InviteHash);
        }
        if (PublicKey is not null)
        {
            writer.WriteRaw(PublicKey);
        }
        if (Block is not null)
        {
            writer.WriteBytes(Block);
        }
        Params.Write(writer);
    }
}

public sealed class PhoneLeaveGroupCallFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x500377f9u;
    public IInputGroupCall Call { get; set; } = null!;
    public int Source { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteInt32(Source);
    }
}

public sealed class PhoneInviteToGroupCallFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x7b393160u;
    public IInputGroupCall Call { get; set; } = null!;
    public List<IInputUser> Users { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Users.Count);
        foreach (var item_0 in Users)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class PhoneDiscardGroupCallFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x7a777135u;
    public IInputGroupCall Call { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
    }
}

public sealed class PhoneToggleGroupCallSettingsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x974392f2u;
    public bool ResetInviteHash { get; set; }
    public IInputGroupCall Call { get; set; } = null!;
    public bool? JoinMuted { get; set; }
    public bool? MessagesEnabled { get; set; }
    public long? SendPaidMessagesStars { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ResetInviteHash) flags |= 1 << 1;
        if (JoinMuted is not null) flags |= 1 << 0;
        if (MessagesEnabled is not null) flags |= 1 << 2;
        if (SendPaidMessagesStars is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        Call.Write(writer);
        if (JoinMuted is not null)
        {
            writer.WriteBool(JoinMuted.Value);
        }
        if (MessagesEnabled is not null)
        {
            writer.WriteBool(MessagesEnabled.Value);
        }
        if (SendPaidMessagesStars is not null)
        {
            writer.WriteInt64(SendPaidMessagesStars.Value);
        }
    }
}

public sealed class PhoneGetGroupCallFunc : ITLMethod<IPhoneGroupCall>
{
    public uint ConstructorId => 0x041845dbu;
    public IInputGroupCall Call { get; set; } = null!;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteInt32(Limit);
    }
}

public sealed class PhoneGetGroupParticipantsFunc : ITLMethod<IPhoneGroupParticipants>
{
    public uint ConstructorId => 0xc558d8abu;
    public IInputGroupCall Call { get; set; } = null!;
    public List<IInputPeer> Ids { get; set; } = [];
    public List<int> Sources { get; set; } = [];
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Ids.Count);
        foreach (var item_0 in Ids)
        {
            item_0.Write(writer);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Sources.Count);
        foreach (var item_0 in Sources)
        {
            writer.WriteInt32(item_0);
        }
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class PhoneCheckGroupCallFunc : ITLMethod<List<int>>
{
    public uint ConstructorId => 0xb59cf977u;
    public IInputGroupCall Call { get; set; } = null!;
    public List<int> Sources { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Sources.Count);
        foreach (var item_0 in Sources)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class PhoneToggleGroupCallRecordFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf128c708u;
    public bool Start { get; set; }
    public bool Video { get; set; }
    public IInputGroupCall Call { get; set; } = null!;
    public string? Title { get; set; }
    public bool? VideoPortrait { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Start) flags |= 1 << 0;
        if (Video) flags |= 1 << 2;
        if (Title is not null) flags |= 1 << 1;
        if (VideoPortrait is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Call.Write(writer);
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
        if (VideoPortrait is not null)
        {
            writer.WriteBool(VideoPortrait.Value);
        }
    }
}

public sealed class PhoneEditGroupCallParticipantFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xa5273abfu;
    public IInputGroupCall Call { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;
    public bool? Muted { get; set; }
    public int? Volume { get; set; }
    public bool? RaiseHand { get; set; }
    public bool? VideoStopped { get; set; }
    public bool? VideoPaused { get; set; }
    public bool? PresentationPaused { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Muted is not null) flags |= 1 << 0;
        if (Volume is not null) flags |= 1 << 1;
        if (RaiseHand is not null) flags |= 1 << 2;
        if (VideoStopped is not null) flags |= 1 << 3;
        if (VideoPaused is not null) flags |= 1 << 4;
        if (PresentationPaused is not null) flags |= 1 << 5;
        writer.WriteInt32(flags);
        Call.Write(writer);
        Participant.Write(writer);
        if (Muted is not null)
        {
            writer.WriteBool(Muted.Value);
        }
        if (Volume is not null)
        {
            writer.WriteInt32(Volume.Value);
        }
        if (RaiseHand is not null)
        {
            writer.WriteBool(RaiseHand.Value);
        }
        if (VideoStopped is not null)
        {
            writer.WriteBool(VideoStopped.Value);
        }
        if (VideoPaused is not null)
        {
            writer.WriteBool(VideoPaused.Value);
        }
        if (PresentationPaused is not null)
        {
            writer.WriteBool(PresentationPaused.Value);
        }
    }
}

public sealed class PhoneEditGroupCallTitleFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x1ca6ac0au;
    public IInputGroupCall Call { get; set; } = null!;
    public string Title { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteString(Title);
    }
}

public sealed class PhoneGetGroupCallJoinAsFunc : ITLMethod<IPhoneJoinAsPeers>
{
    public uint ConstructorId => 0xef7c213au;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class PhoneExportGroupCallInviteFunc : ITLMethod<IPhoneExportedGroupCallInvite>
{
    public uint ConstructorId => 0xe6aa647fu;
    public bool CanSelfUnmute { get; set; }
    public IInputGroupCall Call { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (CanSelfUnmute) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Call.Write(writer);
    }
}

public sealed class PhoneToggleGroupCallStartSubscriptionFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x219c34e6u;
    public IInputGroupCall Call { get; set; } = null!;
    public bool Subscribed { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteBool(Subscribed);
    }
}

public sealed class PhoneStartScheduledGroupCallFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x5680e342u;
    public IInputGroupCall Call { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
    }
}

public sealed class PhoneSaveDefaultGroupCallJoinAsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x575e1f8cu;
    public IInputPeer Peer { get; set; } = null!;
    public IInputPeer JoinAs { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        JoinAs.Write(writer);
    }
}

public sealed class PhoneJoinGroupCallPresentationFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xcbea6bc4u;
    public IInputGroupCall Call { get; set; } = null!;
    public IDataJSON Params { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        Params.Write(writer);
    }
}

public sealed class PhoneLeaveGroupCallPresentationFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x1c50d144u;
    public IInputGroupCall Call { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
    }
}

public sealed class PhoneGetGroupCallStreamChannelsFunc : ITLMethod<IPhoneGroupCallStreamChannels>
{
    public uint ConstructorId => 0x1ab21940u;
    public IInputGroupCall Call { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
    }
}

public sealed class PhoneGetGroupCallStreamRtmpUrlFunc : ITLMethod<IPhoneGroupCallStreamRtmpUrl>
{
    public uint ConstructorId => 0x5af4c73au;
    public bool LiveStory { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public bool Revoke { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (LiveStory) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteBool(Revoke);
    }
}

public sealed class PhoneSaveCallLogFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x41248786u;
    public IInputPhoneCall Peer { get; set; } = null!;
    public IInputFile File { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        File.Write(writer);
    }
}

public sealed class PhoneCreateConferenceCallFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x7d0444bbu;
    public bool Muted { get; set; }
    public bool VideoStopped { get; set; }
    public bool Join { get; set; }
    public int RandomId { get; set; }
    public byte[]? PublicKey { get; set; }
    public byte[]? Block { get; set; }
    public IDataJSON? Params { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Muted) flags |= 1 << 0;
        if (VideoStopped) flags |= 1 << 2;
        if (Join) flags |= 1 << 3;
        if (PublicKey is not null) flags |= 1 << 3;
        if (Block is not null) flags |= 1 << 3;
        if (Params is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        writer.WriteInt32(RandomId);
        if (PublicKey is not null)
        {
            writer.WriteRaw(PublicKey);
        }
        if (Block is not null)
        {
            writer.WriteBytes(Block);
        }
        if (Params is not null)
        {
            Params.Write(writer);
        }
    }
}

public sealed class PhoneDeleteConferenceCallParticipantsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x8ca60525u;
    public bool OnlyLeft { get; set; }
    public bool Kick { get; set; }
    public IInputGroupCall Call { get; set; } = null!;
    public List<long> Ids { get; set; } = [];
    public byte[] Block { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (OnlyLeft) flags |= 1 << 0;
        if (Kick) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Call.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Ids.Count);
        foreach (var item_0 in Ids)
        {
            writer.WriteInt64(item_0);
        }
        writer.WriteBytes(Block);
    }
}

public sealed class PhoneSendConferenceCallBroadcastFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xc6701900u;
    public IInputGroupCall Call { get; set; } = null!;
    public byte[] Block { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteBytes(Block);
    }
}

public sealed class PhoneInviteConferenceCallParticipantFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xbcf22685u;
    public bool Video { get; set; }
    public IInputGroupCall Call { get; set; } = null!;
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Video) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Call.Write(writer);
        UserId.Write(writer);
    }
}

public sealed class PhoneDeclineConferenceCallInviteFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x3c479971u;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(MsgId);
    }
}

public sealed class PhoneGetGroupCallChainBlocksFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xee9f88a6u;
    public IInputGroupCall Call { get; set; } = null!;
    public int SubChainId { get; set; }
    public int Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteInt32(SubChainId);
        writer.WriteInt32(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class PhoneSendGroupCallMessageFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xb1d11410u;
    public IInputGroupCall Call { get; set; } = null!;
    public long RandomId { get; set; }
    public ITextWithEntities Message { get; set; } = null!;
    public long? AllowPaidStars { get; set; }
    public IInputPeer? SendAs { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (AllowPaidStars is not null) flags |= 1 << 0;
        if (SendAs is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Call.Write(writer);
        writer.WriteInt64(RandomId);
        Message.Write(writer);
        if (AllowPaidStars is not null)
        {
            writer.WriteInt64(AllowPaidStars.Value);
        }
        if (SendAs is not null)
        {
            SendAs.Write(writer);
        }
    }
}

public sealed class PhoneSendGroupCallEncryptedMessageFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xe5afa56du;
    public IInputGroupCall Call { get; set; } = null!;
    public byte[] EncryptedMessage { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteBytes(EncryptedMessage);
    }
}

public sealed class PhoneDeleteGroupCallMessagesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf64f54f7u;
    public bool ReportSpam { get; set; }
    public IInputGroupCall Call { get; set; } = null!;
    public List<int> Messages { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ReportSpam) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Call.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Messages.Count);
        foreach (var item_0 in Messages)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class PhoneDeleteGroupCallParticipantMessagesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x1dbfeca0u;
    public bool ReportSpam { get; set; }
    public IInputGroupCall Call { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ReportSpam) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Call.Write(writer);
        Participant.Write(writer);
    }
}

public sealed class PhoneGetGroupCallStarsFunc : ITLMethod<IPhoneGroupCallStars>
{
    public uint ConstructorId => 0x6f636302u;
    public IInputGroupCall Call { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
    }
}

public sealed class PhoneSaveDefaultSendAsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4167add1u;
    public IInputGroupCall Call { get; set; } = null!;
    public IInputPeer SendAs { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        SendAs.Write(writer);
    }
}

public sealed class LangpackGetLangPackFunc : ITLMethod<ILangPackDifference>
{
    public uint ConstructorId => 0xf2f2330au;
    public string LangPack { get; set; } = string.Empty;
    public string LangCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(LangPack);
        writer.WriteString(LangCode);
    }
}

public sealed class LangpackGetStringsFunc : ITLMethod<List<ILangPackString>>
{
    public uint ConstructorId => 0xefea3803u;
    public string LangPack { get; set; } = string.Empty;
    public string LangCode { get; set; } = string.Empty;
    public List<string> Keys { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(LangPack);
        writer.WriteString(LangCode);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Keys.Count);
        foreach (var item_0 in Keys)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class LangpackGetDifferenceFunc : ITLMethod<ILangPackDifference>
{
    public uint ConstructorId => 0xcd984aa5u;
    public string LangPack { get; set; } = string.Empty;
    public string LangCode { get; set; } = string.Empty;
    public int FromVersion { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(LangPack);
        writer.WriteString(LangCode);
        writer.WriteInt32(FromVersion);
    }
}

public sealed class LangpackGetLanguagesFunc : ITLMethod<List<ILangPackLanguage>>
{
    public uint ConstructorId => 0x42c6978fu;
    public string LangPack { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(LangPack);
    }
}

public sealed class LangpackGetLanguageFunc : ITLMethod<ILangPackLanguage>
{
    public uint ConstructorId => 0x6a596502u;
    public string LangPack { get; set; } = string.Empty;
    public string LangCode { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(LangPack);
        writer.WriteString(LangCode);
    }
}

public sealed class FoldersEditPeerFoldersFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x6847d0abu;
    public List<IInputFolderPeer> FolderPeers { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(FolderPeers.Count);
        foreach (var item_0 in FolderPeers)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class StatsGetBroadcastStatsFunc : ITLMethod<IStatsBroadcastStats>
{
    public uint ConstructorId => 0xab42441au;
    public bool Dark { get; set; }
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Dark) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
    }
}

public sealed class StatsLoadAsyncGraphFunc : ITLMethod<IStatsGraph>
{
    public uint ConstructorId => 0x621d5fa0u;
    public string Token { get; set; } = string.Empty;
    public long? X { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (X is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Token);
        if (X is not null)
        {
            writer.WriteInt64(X.Value);
        }
    }
}

public sealed class StatsGetMegagroupStatsFunc : ITLMethod<IStatsMegagroupStats>
{
    public uint ConstructorId => 0xdcdf8607u;
    public bool Dark { get; set; }
    public IInputChannel Channel { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Dark) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
    }
}

public sealed class StatsGetMessagePublicForwardsFunc : ITLMethod<IStatsPublicForwards>
{
    public uint ConstructorId => 0x5f150144u;
    public IInputChannel Channel { get; set; } = null!;
    public int MsgId { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteInt32(MsgId);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class StatsGetMessageStatsFunc : ITLMethod<IStatsMessageStats>
{
    public uint ConstructorId => 0xb6e0a3f5u;
    public bool Dark { get; set; }
    public IInputChannel Channel { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Dark) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Channel.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class StatsGetStoryStatsFunc : ITLMethod<IStatsStoryStats>
{
    public uint ConstructorId => 0x374fef40u;
    public bool Dark { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Dark) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
    }
}

public sealed class StatsGetStoryPublicForwardsFunc : ITLMethod<IStatsPublicForwards>
{
    public uint ConstructorId => 0xa6437ef6u;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class StatsGetPollStatsFunc : ITLMethod<IStatsPollStats>
{
    public uint ConstructorId => 0xc27dfa68u;
    public bool Dark { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Dark) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class ChatlistsExportChatlistInviteFunc : ITLMethod<IChatlistsExportedChatlistInvite>
{
    public uint ConstructorId => 0x8472478eu;
    public IInputChatlist Chatlist { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public List<IInputPeer> Peers { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Chatlist.Write(writer);
        writer.WriteString(Title);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Peers.Count);
        foreach (var item_0 in Peers)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class ChatlistsDeleteExportedInviteFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x719c5c5eu;
    public IInputChatlist Chatlist { get; set; } = null!;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Chatlist.Write(writer);
        writer.WriteString(Slug);
    }
}

public sealed class ChatlistsEditExportedInviteFunc : ITLMethod<IExportedChatlistInvite>
{
    public uint ConstructorId => 0x653db63du;
    public IInputChatlist Chatlist { get; set; } = null!;
    public string Slug { get; set; } = string.Empty;
    public string? Title { get; set; }
    public List<IInputPeer>? Peers { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Title is not null) flags |= 1 << 1;
        if (Peers is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Chatlist.Write(writer);
        writer.WriteString(Slug);
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
        if (Peers is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Peers.Count);
            foreach (var item_0 in Peers)
            {
                item_0.Write(writer);
            }
        }
    }
}

public sealed class ChatlistsGetExportedInvitesFunc : ITLMethod<IChatlistsExportedInvites>
{
    public uint ConstructorId => 0xce03da83u;
    public IInputChatlist Chatlist { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Chatlist.Write(writer);
    }
}

public sealed class ChatlistsCheckChatlistInviteFunc : ITLMethod<IChatlistsChatlistInvite>
{
    public uint ConstructorId => 0x41c10fffu;
    public string Slug { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
    }
}

public sealed class ChatlistsJoinChatlistInviteFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xa6b1e39au;
    public string Slug { get; set; } = string.Empty;
    public List<IInputPeer> Peers { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Slug);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Peers.Count);
        foreach (var item_0 in Peers)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class ChatlistsGetChatlistUpdatesFunc : ITLMethod<IChatlistsChatlistUpdates>
{
    public uint ConstructorId => 0x89419521u;
    public IInputChatlist Chatlist { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Chatlist.Write(writer);
    }
}

public sealed class ChatlistsJoinChatlistUpdatesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xe089f8f5u;
    public IInputChatlist Chatlist { get; set; } = null!;
    public List<IInputPeer> Peers { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Chatlist.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Peers.Count);
        foreach (var item_0 in Peers)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class ChatlistsHideChatlistUpdatesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x66e486fbu;
    public IInputChatlist Chatlist { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Chatlist.Write(writer);
    }
}

public sealed class ChatlistsGetLeaveChatlistSuggestionsFunc : ITLMethod<List<IPeer>>
{
    public uint ConstructorId => 0xfdbcd714u;
    public IInputChatlist Chatlist { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Chatlist.Write(writer);
    }
}

public sealed class ChatlistsLeaveChatlistFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x74fae13au;
    public IInputChatlist Chatlist { get; set; } = null!;
    public List<IInputPeer> Peers { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Chatlist.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Peers.Count);
        foreach (var item_0 in Peers)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class StoriesCanSendStoryFunc : ITLMethod<IStoriesCanSendStoryCount>
{
    public uint ConstructorId => 0x30eb63f0u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class StoriesSendStoryFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x8f9e6898u;
    public bool Pinned { get; set; }
    public bool Noforwards { get; set; }
    public bool FwdModified { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public IInputMedia Media { get; set; } = null!;
    public List<IMediaArea>? MediaAreas { get; set; }
    public string? Caption { get; set; }
    public List<IMessageEntity>? Entities { get; set; }
    public List<IInputPrivacyRule> PrivacyRules { get; set; } = [];
    public long RandomId { get; set; }
    public int? Period { get; set; }
    public IInputPeer? FwdFromId { get; set; }
    public int? FwdFromStory { get; set; }
    public List<int>? Albums { get; set; }
    public IInputDocument? Music { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Pinned) flags |= 1 << 2;
        if (Noforwards) flags |= 1 << 4;
        if (FwdModified) flags |= 1 << 7;
        if (MediaAreas is not null) flags |= 1 << 5;
        if (Caption is not null) flags |= 1 << 0;
        if (Entities is not null) flags |= 1 << 1;
        if (Period is not null) flags |= 1 << 3;
        if (FwdFromId is not null) flags |= 1 << 6;
        if (FwdFromStory is not null) flags |= 1 << 6;
        if (Albums is not null) flags |= 1 << 8;
        if (Music is not null) flags |= 1 << 9;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        Media.Write(writer);
        if (MediaAreas is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(MediaAreas.Count);
            foreach (var item_0 in MediaAreas)
            {
                item_0.Write(writer);
            }
        }
        if (Caption is not null)
        {
            writer.WriteString(Caption);
        }
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(PrivacyRules.Count);
        foreach (var item_0 in PrivacyRules)
        {
            item_0.Write(writer);
        }
        writer.WriteInt64(RandomId);
        if (Period is not null)
        {
            writer.WriteInt32(Period.Value);
        }
        if (FwdFromId is not null)
        {
            FwdFromId.Write(writer);
        }
        if (FwdFromStory is not null)
        {
            writer.WriteInt32(FwdFromStory.Value);
        }
        if (Albums is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Albums.Count);
            foreach (var item_0 in Albums)
            {
                writer.WriteInt32(item_0);
            }
        }
        if (Music is not null)
        {
            Music.Write(writer);
        }
    }
}

public sealed class StoriesEditStoryFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x2c63a72bu;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public IInputMedia? Media { get; set; }
    public List<IMediaArea>? MediaAreas { get; set; }
    public string? Caption { get; set; }
    public List<IMessageEntity>? Entities { get; set; }
    public List<IInputPrivacyRule>? PrivacyRules { get; set; }
    public IInputDocument? Music { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Media is not null) flags |= 1 << 0;
        if (MediaAreas is not null) flags |= 1 << 3;
        if (Caption is not null) flags |= 1 << 1;
        if (Entities is not null) flags |= 1 << 1;
        if (PrivacyRules is not null) flags |= 1 << 2;
        if (Music is not null) flags |= 1 << 4;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        if (Media is not null)
        {
            Media.Write(writer);
        }
        if (MediaAreas is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(MediaAreas.Count);
            foreach (var item_0 in MediaAreas)
            {
                item_0.Write(writer);
            }
        }
        if (Caption is not null)
        {
            writer.WriteString(Caption);
        }
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        if (PrivacyRules is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(PrivacyRules.Count);
            foreach (var item_0 in PrivacyRules)
            {
                item_0.Write(writer);
            }
        }
        if (Music is not null)
        {
            Music.Write(writer);
        }
    }
}

public sealed class StoriesDeleteStoriesFunc : ITLMethod<List<int>>
{
    public uint ConstructorId => 0xae59db5fu;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class StoriesTogglePinnedFunc : ITLMethod<List<int>>
{
    public uint ConstructorId => 0x9a75a1efu;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];
    public bool Pinned { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
        writer.WriteBool(Pinned);
    }
}

public sealed class StoriesGetAllStoriesFunc : ITLMethod<IStoriesAllStories>
{
    public uint ConstructorId => 0xeeb0d625u;
    public bool Next { get; set; }
    public bool Hidden { get; set; }
    public string? State { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Next) flags |= 1 << 1;
        if (Hidden) flags |= 1 << 2;
        if (State is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (State is not null)
        {
            writer.WriteString(State);
        }
    }
}

public sealed class StoriesGetPinnedStoriesFunc : ITLMethod<IStoriesStories>
{
    public uint ConstructorId => 0x5821a5dcu;
    public IInputPeer Peer { get; set; } = null!;
    public int OffsetId { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(Limit);
    }
}

public sealed class StoriesGetStoriesArchiveFunc : ITLMethod<IStoriesStories>
{
    public uint ConstructorId => 0xb4352016u;
    public IInputPeer Peer { get; set; } = null!;
    public int OffsetId { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(OffsetId);
        writer.WriteInt32(Limit);
    }
}

public sealed class StoriesGetStoriesByIDFunc : ITLMethod<IStoriesStories>
{
    public uint ConstructorId => 0x5774ca74u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class StoriesToggleAllStoriesHiddenFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x7c2557c4u;
    public bool Hidden { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBool(Hidden);
    }
}

public sealed class StoriesReadStoriesFunc : ITLMethod<List<int>>
{
    public uint ConstructorId => 0xa556dac8u;
    public IInputPeer Peer { get; set; } = null!;
    public int MaxId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MaxId);
    }
}

public sealed class StoriesIncrementStoryViewsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xb2028afbu;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class StoriesGetStoryViewsListFunc : ITLMethod<IStoriesStoryViewsList>
{
    public uint ConstructorId => 0x7ed23c57u;
    public bool JustContacts { get; set; }
    public bool ReactionsFirst { get; set; }
    public bool ForwardsFirst { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string? Q { get; set; }
    public int Id { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (JustContacts) flags |= 1 << 0;
        if (ReactionsFirst) flags |= 1 << 2;
        if (ForwardsFirst) flags |= 1 << 3;
        if (Q is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (Q is not null)
        {
            writer.WriteString(Q);
        }
        writer.WriteInt32(Id);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class StoriesGetStoriesViewsFunc : ITLMethod<IStoriesStoryViews>
{
    public uint ConstructorId => 0x28e16cc8u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class StoriesExportStoryLinkFunc : ITLMethod<IExportedStoryLink>
{
    public uint ConstructorId => 0x7b8def20u;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Id);
    }
}

public sealed class StoriesReportFunc : ITLMethod<IReportResult>
{
    public uint ConstructorId => 0x19d8eb45u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];
    public byte[] Option { get; set; } = [];
    public string Message { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
        writer.WriteBytes(Option);
        writer.WriteString(Message);
    }
}

public sealed class StoriesActivateStealthModeFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x57bbd166u;
    public bool Past { get; set; }
    public bool Future { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Past) flags |= 1 << 0;
        if (Future) flags |= 1 << 1;
        writer.WriteInt32(flags);
    }
}

public sealed class StoriesSendReactionFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x7fd736b2u;
    public bool AddToRecent { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int StoryId { get; set; }
    public IReaction Reaction { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (AddToRecent) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(StoryId);
        Reaction.Write(writer);
    }
}

public sealed class StoriesGetPeerStoriesFunc : ITLMethod<IStoriesPeerStories>
{
    public uint ConstructorId => 0x2c4ada50u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class StoriesGetAllReadPeerStoriesFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x9b5ae7f9u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class StoriesGetPeerMaxIDsFunc : ITLMethod<List<IRecentStory>>
{
    public uint ConstructorId => 0x78499170u;
    public List<IInputPeer> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
    }
}

public sealed class StoriesGetChatsToSendFunc : ITLMethod<IMessagesChats>
{
    public uint ConstructorId => 0xa56a8b60u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class StoriesTogglePeerStoriesHiddenFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xbd0415c4u;
    public IInputPeer Peer { get; set; } = null!;
    public bool Hidden { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBool(Hidden);
    }
}

public sealed class StoriesGetStoryReactionsListFunc : ITLMethod<IStoriesStoryReactionsList>
{
    public uint ConstructorId => 0xb9b2881fu;
    public bool ForwardsFirst { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public IReaction? Reaction { get; set; }
    public string? Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ForwardsFirst) flags |= 1 << 2;
        if (Reaction is not null) flags |= 1 << 0;
        if (Offset is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        if (Reaction is not null)
        {
            Reaction.Write(writer);
        }
        if (Offset is not null)
        {
            writer.WriteString(Offset);
        }
        writer.WriteInt32(Limit);
    }
}

public sealed class StoriesTogglePinnedToTopFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x0b297e9bu;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class StoriesSearchPostsFunc : ITLMethod<IStoriesFoundStories>
{
    public uint ConstructorId => 0xd1810907u;
    public string? Hashtag { get; set; }
    public IMediaArea? Area { get; set; }
    public IInputPeer? Peer { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Hashtag is not null) flags |= 1 << 0;
        if (Area is not null) flags |= 1 << 1;
        if (Peer is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        if (Hashtag is not null)
        {
            writer.WriteString(Hashtag);
        }
        if (Area is not null)
        {
            Area.Write(writer);
        }
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class StoriesCreateAlbumFunc : ITLMethod<IStoryAlbum>
{
    public uint ConstructorId => 0xa36396e5u;
    public IInputPeer Peer { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public List<int> Stories { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteString(Title);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Stories.Count);
        foreach (var item_0 in Stories)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class StoriesUpdateAlbumFunc : ITLMethod<IStoryAlbum>
{
    public uint ConstructorId => 0x5e5259b6u;
    public IInputPeer Peer { get; set; } = null!;
    public int AlbumId { get; set; }
    public string? Title { get; set; }
    public List<int>? DeleteStories { get; set; }
    public List<int>? AddStories { get; set; }
    public List<int>? Order { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Title is not null) flags |= 1 << 0;
        if (DeleteStories is not null) flags |= 1 << 1;
        if (AddStories is not null) flags |= 1 << 2;
        if (Order is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(AlbumId);
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
        if (DeleteStories is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(DeleteStories.Count);
            foreach (var item_0 in DeleteStories)
            {
                writer.WriteInt32(item_0);
            }
        }
        if (AddStories is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(AddStories.Count);
            foreach (var item_0 in AddStories)
            {
                writer.WriteInt32(item_0);
            }
        }
        if (Order is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Order.Count);
            foreach (var item_0 in Order)
            {
                writer.WriteInt32(item_0);
            }
        }
    }
}

public sealed class StoriesReorderAlbumsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8535fbd9u;
    public IInputPeer Peer { get; set; } = null!;
    public List<int> Order { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Order.Count);
        foreach (var item_0 in Order)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class StoriesDeleteAlbumFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8d3456d0u;
    public IInputPeer Peer { get; set; } = null!;
    public int AlbumId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(AlbumId);
    }
}

public sealed class StoriesGetAlbumsFunc : ITLMethod<IStoriesAlbums>
{
    public uint ConstructorId => 0x25b3eac7u;
    public IInputPeer Peer { get; set; } = null!;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt64(Hash);
    }
}

public sealed class StoriesGetAlbumStoriesFunc : ITLMethod<IStoriesStories>
{
    public uint ConstructorId => 0xac806d61u;
    public IInputPeer Peer { get; set; } = null!;
    public int AlbumId { get; set; }
    public int Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(AlbumId);
        writer.WriteInt32(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class StoriesStartLiveFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd069ccdeu;
    public bool Pinned { get; set; }
    public bool Noforwards { get; set; }
    public bool RtmpStream { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string? Caption { get; set; }
    public List<IMessageEntity>? Entities { get; set; }
    public List<IInputPrivacyRule> PrivacyRules { get; set; } = [];
    public long RandomId { get; set; }
    public bool? MessagesEnabled { get; set; }
    public long? SendPaidMessagesStars { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Pinned) flags |= 1 << 2;
        if (Noforwards) flags |= 1 << 4;
        if (RtmpStream) flags |= 1 << 5;
        if (Caption is not null) flags |= 1 << 0;
        if (Entities is not null) flags |= 1 << 1;
        if (MessagesEnabled is not null) flags |= 1 << 6;
        if (SendPaidMessagesStars is not null) flags |= 1 << 7;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (Caption is not null)
        {
            writer.WriteString(Caption);
        }
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(PrivacyRules.Count);
        foreach (var item_0 in PrivacyRules)
        {
            item_0.Write(writer);
        }
        writer.WriteInt64(RandomId);
        if (MessagesEnabled is not null)
        {
            writer.WriteBool(MessagesEnabled.Value);
        }
        if (SendPaidMessagesStars is not null)
        {
            writer.WriteInt64(SendPaidMessagesStars.Value);
        }
    }
}

public sealed class PremiumGetBoostsListFunc : ITLMethod<IPremiumBoostsList>
{
    public uint ConstructorId => 0x60f67660u;
    public bool Gifts { get; set; }
    public IInputPeer Peer { get; set; } = null!;
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Gifts) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class PremiumGetMyBoostsFunc : ITLMethod<IPremiumMyBoosts>
{
    public uint ConstructorId => 0x0be77b4au;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class PremiumApplyBoostFunc : ITLMethod<IPremiumMyBoosts>
{
    public uint ConstructorId => 0x6b7da746u;
    public List<int>? Slots { get; set; }
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Slots is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Slots is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Slots.Count);
            foreach (var item_0 in Slots)
            {
                writer.WriteInt32(item_0);
            }
        }
        Peer.Write(writer);
    }
}

public sealed class PremiumGetBoostsStatusFunc : ITLMethod<IPremiumBoostsStatus>
{
    public uint ConstructorId => 0x042f1f61u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class PremiumGetUserBoostsFunc : ITLMethod<IPremiumBoostsList>
{
    public uint ConstructorId => 0x39854d1fu;
    public IInputPeer Peer { get; set; } = null!;
    public IInputUser UserId { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        UserId.Write(writer);
    }
}

public sealed class SmsjobsIsEligibleToJoinFunc : ITLMethod<ISmsjobsEligibilityToJoin>
{
    public uint ConstructorId => 0x0edc39d0u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class SmsjobsJoinFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xa74ece2du;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class SmsjobsLeaveFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x9898ad73u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class SmsjobsUpdateSettingsFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x093fa0bfu;
    public bool AllowInternational { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (AllowInternational) flags |= 1 << 0;
        writer.WriteInt32(flags);
    }
}

public sealed class SmsjobsGetStatusFunc : ITLMethod<ISmsjobsStatus>
{
    public uint ConstructorId => 0x10a698e8u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class SmsjobsGetSmsJobFunc : ITLMethod<ISmsJob>
{
    public uint ConstructorId => 0x778d902fu;
    public string JobId { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(JobId);
    }
}

public sealed class SmsjobsFinishJobFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4f1ebf24u;
    public string JobId { get; set; } = string.Empty;
    public string? Error { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Error is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(JobId);
        if (Error is not null)
        {
            writer.WriteString(Error);
        }
    }
}

public sealed class FragmentGetCollectibleInfoFunc : ITLMethod<IFragmentCollectibleInfo>
{
    public uint ConstructorId => 0xbe1e85bau;
    public IInputCollectible Collectible { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Collectible.Write(writer);
    }
}

public sealed class FragmentAssignUsernameFunc : ITLMethod<IFragmentAssignUsernameResult>
{
    public uint ConstructorId => 0x62c97de4u;
    public IInputPeer? Peer { get; set; }
    public string Username { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Peer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        writer.WriteString(Username);
    }
}

public sealed class AicomposeCreateToneFunc : ITLMethod<IAiComposeTone>
{
    public uint ConstructorId => 0x4aa83913u;
    public bool DisplayAuthor { get; set; }
    public long EmojiId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Prompt { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (DisplayAuthor) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(EmojiId);
        writer.WriteString(Title);
        writer.WriteString(Prompt);
    }
}

public sealed class AicomposeUpdateToneFunc : ITLMethod<IAiComposeTone>
{
    public uint ConstructorId => 0x903bcf59u;
    public IInputAiComposeTone Tone { get; set; } = null!;
    public bool? DisplayAuthor { get; set; }
    public long? EmojiId { get; set; }
    public string? Title { get; set; }
    public string? Prompt { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (DisplayAuthor is not null) flags |= 1 << 0;
        if (EmojiId is not null) flags |= 1 << 1;
        if (Title is not null) flags |= 1 << 2;
        if (Prompt is not null) flags |= 1 << 3;
        writer.WriteInt32(flags);
        Tone.Write(writer);
        if (DisplayAuthor is not null)
        {
            writer.WriteBool(DisplayAuthor.Value);
        }
        if (EmojiId is not null)
        {
            writer.WriteInt64(EmojiId.Value);
        }
        if (Title is not null)
        {
            writer.WriteString(Title);
        }
        if (Prompt is not null)
        {
            writer.WriteString(Prompt);
        }
    }
}

public sealed class AicomposeSaveToneFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1782cbb1u;
    public IInputAiComposeTone Tone { get; set; } = null!;
    public bool Unsave { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Tone.Write(writer);
        writer.WriteBool(Unsave);
    }
}

public sealed class AicomposeDeleteToneFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xdd39316au;
    public IInputAiComposeTone Tone { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Tone.Write(writer);
    }
}

public sealed class AicomposeGetToneFunc : ITLMethod<IAicomposeTones>
{
    public uint ConstructorId => 0xb2e8ba03u;
    public IInputAiComposeTone Tone { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Tone.Write(writer);
    }
}

public sealed class AicomposeGetTonesFunc : ITLMethod<IAicomposeTones>
{
    public uint ConstructorId => 0xabd59201u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AicomposeGetToneExampleFunc : ITLMethod<IAiComposeToneExample>
{
    public uint ConstructorId => 0xd1b4ab14u;
    public IInputAiComposeTone Tone { get; set; } = null!;
    public int Num { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Tone.Write(writer);
        writer.WriteInt32(Num);
    }
}

public sealed class AicomposeSetChatStyleFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x5d9939c0u;
    public IInputPeer Peer { get; set; } = null!;
    public IInputAiComposeStyle? Style { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Style is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        if (Style is not null)
        {
            Style.Write(writer);
        }
    }
}

public sealed class CommunitiesCreateFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xa63859ecu;
    public bool Hidden { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? About { get; set; }
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Hidden) flags |= 1 << 1;
        if (About is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteString(Title);
        if (About is not null)
        {
            writer.WriteString(About);
        }
        Peer.Write(writer);
    }
}

public sealed class CommunitiesTogglePeerLinkFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x736dcfeau;
    public bool Visible { get; set; }
    public bool Hidden { get; set; }
    public bool Deleted { get; set; }
    public IInputChannel Community { get; set; } = null!;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Visible) flags |= 1 << 0;
        if (Hidden) flags |= 1 << 1;
        if (Deleted) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Community.Write(writer);
        Peer.Write(writer);
    }
}

public sealed class CommunitiesGetJoinedCommunitiesFunc : ITLMethod<IMessagesChats>
{
    public uint ConstructorId => 0xa663e830u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class CommunitiesToggleCommunityCollapsedInDialogsFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd766e3eau;
    public bool Collapsed { get; set; }
    public IInputChannel Community { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Collapsed) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Community.Write(writer);
    }
}

public sealed class CommunitiesGetPeerLinkRequestsFunc : ITLMethod<ICommunitiesPeerLinkRequests>
{
    public uint ConstructorId => 0x93773344u;
    public IInputChannel Community { get; set; } = null!;
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Community.Write(writer);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class CommunitiesTogglePeerLinkRequestApprovalFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x8c8219a8u;
    public bool Reject { get; set; }
    public IInputChannel Community { get; set; } = null!;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Reject) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Community.Write(writer);
        Peer.Write(writer);
    }
}

public sealed class CommunitiesToggleAllPeerLinkRequestApprovalFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xbfe3dd3du;
    public bool Reject { get; set; }
    public IInputChannel Community { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Reject) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Community.Write(writer);
    }
}

public sealed class CommunitiesToggleParticipantBannedFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x9967ad0fu;
    public bool Unban { get; set; }
    public IInputChannel Community { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Unban) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Community.Write(writer);
        Participant.Write(writer);
    }
}

public sealed class CommunitiesGetParticipantJoinedChatsFunc : ITLMethod<ICommunitiesParticipantJoinedChats>
{
    public uint ConstructorId => 0xf87eababu;
    public IInputChannel Community { get; set; } = null!;
    public IInputPeer Participant { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Community.Write(writer);
        Participant.Write(writer);
    }
}

public sealed class EphemeralSendMessageFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xf3d2c453u;
    public bool InvertMedia { get; set; }
    public bool Welcome { get; set; }
    public bool Anchor { get; set; }
    public bool Noforwards { get; set; }
    public bool Transcribed { get; set; }
    public IInputPeer? Peer { get; set; }
    public IInputUser ReceiverId { get; set; } = null!;
    public long? QueryId { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<ITranscriptionTimestamp>? TranscriptionTimestamps { get; set; }
    public List<IMessageEntity>? Entities { get; set; }
    public IInputMedia? Media { get; set; }
    public IReplyMarkup? ReplyMarkup { get; set; }
    public IInputRichMessage? RichMessage { get; set; }
    public long RandomId { get; set; }
    public IInputReplyTo? ReplyTo { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (InvertMedia) flags |= 1 << 6;
        if (Welcome) flags |= 1 << 7;
        if (Anchor) flags |= 1 << 9;
        if (Noforwards) flags |= 1 << 10;
        if (Transcribed) flags |= 1 << 11;
        if (Peer is not null) flags |= 1 << 8;
        if (QueryId is not null) flags |= 1 << 0;
        if (TranscriptionTimestamps is not null) flags |= 1 << 12;
        if (Entities is not null) flags |= 1 << 1;
        if (Media is not null) flags |= 1 << 2;
        if (ReplyMarkup is not null) flags |= 1 << 3;
        if (RichMessage is not null) flags |= 1 << 4;
        if (ReplyTo is not null) flags |= 1 << 5;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        ReceiverId.Write(writer);
        if (QueryId is not null)
        {
            writer.WriteInt64(QueryId.Value);
        }
        writer.WriteString(Message);
        if (TranscriptionTimestamps is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(TranscriptionTimestamps.Count);
            foreach (var item_0 in TranscriptionTimestamps)
            {
                item_0.Write(writer);
            }
        }
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        if (Media is not null)
        {
            Media.Write(writer);
        }
        if (ReplyMarkup is not null)
        {
            ReplyMarkup.Write(writer);
        }
        if (RichMessage is not null)
        {
            RichMessage.Write(writer);
        }
        writer.WriteInt64(RandomId);
        if (ReplyTo is not null)
        {
            ReplyTo.Write(writer);
        }
    }
}

public sealed class EphemeralDeleteMessageFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x92f6e797u;
    public IInputPeer? Peer { get; set; }
    public IInputUser ReceiverId { get; set; } = null!;
    public int Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Peer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        ReceiverId.Write(writer);
        writer.WriteInt32(Id);
    }
}

public sealed class EphemeralReportMessageFunc : ITLMethod<IReportResult>
{
    public uint ConstructorId => 0x8704f2bfu;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public byte[] Option { get; set; } = [];
    public string Message { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        writer.WriteBytes(Option);
        writer.WriteString(Message);
    }
}

public sealed class EphemeralGetCallbackAnswerFunc : ITLMethod<IMessagesBotCallbackAnswer>
{
    public uint ConstructorId => 0x3fa464c8u;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }
    public byte[]? Data { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Data is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Peer.Write(writer);
        writer.WriteInt32(Id);
        if (Data is not null)
        {
            writer.WriteBytes(Data);
        }
    }
}

public sealed class EphemeralEditMessageFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x22bae135u;
    public bool InvertMedia { get; set; }
    public bool Welcome { get; set; }
    public bool Transcribed { get; set; }
    public IInputPeer? Peer { get; set; }
    public IInputUser ReceiverId { get; set; } = null!;
    public int Id { get; set; }
    public string? Message { get; set; }
    public List<ITranscriptionTimestamp>? TranscriptionTimestamps { get; set; }
    public IInputMedia? Media { get; set; }
    public List<IMessageEntity>? Entities { get; set; }
    public IReplyMarkup? ReplyMarkup { get; set; }
    public IInputRichMessage? RichMessage { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (InvertMedia) flags |= 1 << 5;
        if (Welcome) flags |= 1 << 6;
        if (Transcribed) flags |= 1 << 8;
        if (Peer is not null) flags |= 1 << 7;
        if (Message is not null) flags |= 1 << 0;
        if (TranscriptionTimestamps is not null) flags |= 1 << 9;
        if (Media is not null) flags |= 1 << 3;
        if (Entities is not null) flags |= 1 << 1;
        if (ReplyMarkup is not null) flags |= 1 << 2;
        if (RichMessage is not null) flags |= 1 << 4;
        writer.WriteInt32(flags);
        if (Peer is not null)
        {
            Peer.Write(writer);
        }
        ReceiverId.Write(writer);
        writer.WriteInt32(Id);
        if (Message is not null)
        {
            writer.WriteString(Message);
        }
        if (TranscriptionTimestamps is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(TranscriptionTimestamps.Count);
            foreach (var item_0 in TranscriptionTimestamps)
            {
                item_0.Write(writer);
            }
        }
        if (Media is not null)
        {
            Media.Write(writer);
        }
        if (Entities is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(Entities.Count);
            foreach (var item_0 in Entities)
            {
                item_0.Write(writer);
            }
        }
        if (ReplyMarkup is not null)
        {
            ReplyMarkup.Write(writer);
        }
        if (RichMessage is not null)
        {
            RichMessage.Write(writer);
        }
    }
}

public sealed class EphemeralDeleteWelcomeMessageFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xe882a9e1u;
    public IInputPeer Peer { get; set; } = null!;
    public int Id { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(Id);
    }
}

public sealed class EphemeralDeleteAllWelcomeMessagesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x734f9721u;
    public IInputPeer Peer { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
    }
}

public sealed class EphemeralGetWelcomeMessagesFunc : ITLMethod<IEphemeralWelcomeMessages>
{
    public uint ConstructorId => 0xdb9ac18du;
    public IInputPeer Peer { get; set; } = null!;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt64(Hash);
    }
}

public sealed class ToncenterPerformApiRequestFunc : ITLMethod<IToncenterApiResponse>
{
    public uint ConstructorId => 0x8d7bdd61u;
    public bool Post { get; set; }
    public string Endpoint { get; set; } = string.Empty;
    public string? Query { get; set; }
    public string? Payload { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Post) flags |= 1 << 0;
        if (Query is not null) flags |= 1 << 1;
        if (Payload is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteString(Endpoint);
        if (Query is not null)
        {
            writer.WriteString(Query);
        }
        if (Payload is not null)
        {
            writer.WriteString(Payload);
        }
    }
}

public sealed class ToncenterGetStreamingUrlFunc : ITLMethod<IToncenterStreamingUrl>
{
    public uint ConstructorId => 0xcdaf63c7u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class WalletGetStateFunc : ITLMethod<IWalletState>
{
    public uint ConstructorId => 0xab83b33au;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class WalletGetUserAddressesFunc : ITLMethod<IWalletUserAddresses>
{
    public uint ConstructorId => 0x5275dfddu;
    public bool Force { get; set; }
    public List<IInputUser> Id { get; set; } = [];
    public List<string> Addresses { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Force) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            item_0.Write(writer);
        }
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Addresses.Count);
        foreach (var item_0 in Addresses)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class WalletGetTransactionsFunc : ITLMethod<IWalletTransactions>
{
    public uint ConstructorId => 0xa8830a83u;
    public bool Inbound { get; set; }
    public bool Outbound { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Inbound) flags |= 1 << 0;
        if (Outbound) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class WalletGetTransactionsByIDsFunc : ITLMethod<IWalletTransactions>
{
    public uint ConstructorId => 0x811ceab6u;
    public List<string> Id { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Id.Count);
        foreach (var item_0 in Id)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class WalletGetTransactionsByMsgHashFunc : ITLMethod<IWalletTransactions>
{
    public uint ConstructorId => 0xa6bb795du;
    public List<string> MsgHash { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(MsgHash.Count);
        foreach (var item_0 in MsgHash)
        {
            writer.WriteString(item_0);
        }
    }
}

public sealed class WalletExportSecretPhraseFunc : ITLMethod<IWalletSecretPhraseParts>
{
    public uint ConstructorId => 0x9077c9acu;
    public IInputCheckPasswordSRP? Password { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Password is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Password is not null)
        {
            Password.Write(writer);
        }
    }
}

public sealed class WalletFetchEncryptedSecretPhrasePartFunc : ITLMethod<IWalletEncryptedSecretPhrasePart>
{
    public uint ConstructorId => 0xf53925cfu;
    public string Token { get; set; } = string.Empty;
    public byte[] PublicKey { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Token);
        writer.WriteBytes(PublicKey);
    }
}

public sealed class WalletReplaceWalletFunc : ITLMethod<IWalletState>
{
    public uint ConstructorId => 0xd8c72eecu;
    public IInputWalletReplacement Wallet { get; set; } = null!;
    public IInputCheckPasswordSRP? Password { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Password is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        Wallet.Write(writer);
        if (Password is not null)
        {
            Password.Write(writer);
        }
    }
}

public sealed class WalletDisableBackupFunc : ITLMethod<IWalletState>
{
    public uint ConstructorId => 0x0b0bf0dau;
    public IInputCheckPasswordSRP? Password { get; set; }
    public byte[]? NewPublicKey { get; set; }
    public IWalletOwnershipProof? Proof { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Password is not null) flags |= 1 << 0;
        if (NewPublicKey is not null) flags |= 1 << 1;
        if (Proof is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        if (Password is not null)
        {
            Password.Write(writer);
        }
        if (NewPublicKey is not null)
        {
            writer.WriteBytes(NewPublicKey);
        }
        if (Proof is not null)
        {
            Proof.Write(writer);
        }
    }
}

public sealed class WalletGetBackupHolderDcsFunc : ITLMethod<List<IWalletHolderDc>>
{
    public uint ConstructorId => 0xd179d494u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class WalletEnableBackupFunc : ITLMethod<IWalletState>
{
    public uint ConstructorId => 0x4500c525u;
    public List<byte[]> Parts { get; set; } = [];
    public byte[]? NewPublicKey { get; set; }
    public IWalletOwnershipProof? Proof { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (NewPublicKey is not null) flags |= 1 << 1;
        if (Proof is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Parts.Count);
        foreach (var item_0 in Parts)
        {
            writer.WriteBytes(item_0);
        }
        if (NewPublicKey is not null)
        {
            writer.WriteBytes(NewPublicKey);
        }
        if (Proof is not null)
        {
            Proof.Write(writer);
        }
    }
}

public sealed class WalletGetProofChallengeFunc : ITLMethod<IWalletProofChallenge>
{
    public uint ConstructorId => 0x2025e697u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class WalletSendTransferFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xd9e5d9e2u;
    public byte[] DataNormal { get; set; } = [];
    public byte[]? DataGasless { get; set; }
    public IInputUser UserId { get; set; } = null!;
    public long RandomId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (DataGasless is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteBytes(DataNormal);
        if (DataGasless is not null)
        {
            writer.WriteBytes(DataGasless);
        }
        UserId.Write(writer);
        writer.WriteInt64(RandomId);
    }
}

public sealed class WalletGetGaslessInfoFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0x742df0a1u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class WalletGetExistingWaltBalanceFunc : ITLMethod<IWalletExistingBalance>
{
    public uint ConstructorId => 0x691f4360u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class WalletGetNftsFunc : ITLMethod<IWalletNftItems>
{
    public uint ConstructorId => 0x8c12f3a4u;
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class WalletTonConnectCreateSessionFunc : ITLMethod<ITonConnectSession>
{
    public uint ConstructorId => 0xcc931046u;
    public string DappClientId { get; set; } = string.Empty;
    public string ManifestUrl { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(DappClientId);
        writer.WriteString(ManifestUrl);
    }
}

public sealed class WalletTonConnectRegisterKeyFunc : ITLMethod<IWalletTonConnectChallenge>
{
    public uint ConstructorId => 0x338bcf1cu;
    public long SessionId { get; set; }
    public string ClientId { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(SessionId);
        writer.WriteString(ClientId);
    }
}

public sealed class WalletTonConnectSubmitConnectResultFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xc2c00779u;
    public bool Error { get; set; }
    public long SessionId { get; set; }
    public byte[] ChallengeAnswer { get; set; } = [];
    public byte[] Body { get; set; } = [];
    public string? TraceId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Error) flags |= 1 << 0;
        if (TraceId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteInt64(SessionId);
        writer.WriteBytes(ChallengeAnswer);
        writer.WriteBytes(Body);
        if (TraceId is not null)
        {
            writer.WriteString(TraceId);
        }
    }
}

public sealed class WalletTonConnectGetPendingFunc : ITLMethod<IWalletTonConnectPending>
{
    public uint ConstructorId => 0x11aee065u;
    public string? DappClientId { get; set; }
    public long? SessionId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (DappClientId is not null) flags |= 1 << 0;
        if (SessionId is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        if (DappClientId is not null)
        {
            writer.WriteString(DappClientId);
        }
        if (SessionId is not null)
        {
            writer.WriteInt64(SessionId.Value);
        }
    }
}

public sealed class WalletTonConnectClaimRequestFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x66b57b41u;
    public bool Declined { get; set; }
    public long SessionId { get; set; }
    public int MsgId { get; set; }
    public string AppRequestId { get; set; } = string.Empty;
    public byte[]? ChallengeAnswer { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Declined) flags |= 1 << 1;
        if (ChallengeAnswer is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(SessionId);
        writer.WriteInt32(MsgId);
        writer.WriteString(AppRequestId);
        if (ChallengeAnswer is not null)
        {
            writer.WriteBytes(ChallengeAnswer);
        }
    }
}

public sealed class WalletTonConnectSubmitResponseFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xfac67d3cu;
    public long SessionId { get; set; }
    public int MsgId { get; set; }
    public byte[] Body { get; set; } = [];
    public string? TraceId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TraceId is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(SessionId);
        writer.WriteInt32(MsgId);
        writer.WriteBytes(Body);
        if (TraceId is not null)
        {
            writer.WriteString(TraceId);
        }
    }
}

public sealed class WalletTonConnectNextEventIdFunc : ITLMethod<ITonConnectNextEventId>
{
    public uint ConstructorId => 0x775d7244u;
    public long SessionId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(SessionId);
    }
}

public sealed class WalletTonConnectCloseSessionFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0xd63f61ceu;
    public long SessionId { get; set; }
    public byte[]? Body { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Body is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(SessionId);
        if (Body is not null)
        {
            writer.WriteBytes(Body);
        }
    }
}

public sealed class WalletTonConnectGetSessionsFunc : ITLMethod<IWalletTonConnectSessions>
{
    public uint ConstructorId => 0xa7ffb56eu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class WalletSetCardStickersFunc : ITLMethod<IWalletCard>
{
    public uint ConstructorId => 0x068509acu;
    public List<IInputWalletCardSticker> Stickers { get; set; } = [];
    public string? BgNftAddress { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (BgNftAddress is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Stickers.Count);
        foreach (var item_0 in Stickers)
        {
            item_0.Write(writer);
        }
        if (BgNftAddress is not null)
        {
            writer.WriteString(BgNftAddress);
        }
    }
}

public sealed class WalletGetStakingInfoFunc : ITLMethod<IWalletStakingInfo>
{
    public uint ConstructorId => 0xa75d90fbu;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class WalletStakeFunc : ITLMethod<IWalletStakingPrepared>
{
    public uint ConstructorId => 0x321d6b4fu;
    public bool StakeAll { get; set; }
    public long Amount { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (StakeAll) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(Amount);
    }
}

public sealed class WalletUnstakeFunc : ITLMethod<IWalletStakingPrepared>
{
    public uint ConstructorId => 0xf46f432cu;
    public bool WithdrawAll { get; set; }
    public long Amount { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (WithdrawAll) flags |= 1 << 0;
        writer.WriteInt32(flags);
        writer.WriteInt64(Amount);
    }
}

public sealed class FeedGetFeedFunc : ITLMethod<IFeedFeedMessages>
{
    public uint ConstructorId => 0x9be28f71u;
    public bool OffsetToMaxRead { get; set; }
    public int FilterId { get; set; }
    public IFeedSourcesSettings? Settings { get; set; }
    public IFeedPosition? OffsetPosition { get; set; }
    public int AddOffset { get; set; }
    public int Limit { get; set; }
    public IFeedPosition? MaxPosition { get; set; }
    public IFeedPosition? MinPosition { get; set; }
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (OffsetToMaxRead) flags |= 1 << 3;
        if (Settings is not null) flags |= 1 << 4;
        if (OffsetPosition is not null) flags |= 1 << 0;
        if (MaxPosition is not null) flags |= 1 << 1;
        if (MinPosition is not null) flags |= 1 << 2;
        writer.WriteInt32(flags);
        writer.WriteInt32(FilterId);
        if (Settings is not null)
        {
            Settings.Write(writer);
        }
        if (OffsetPosition is not null)
        {
            OffsetPosition.Write(writer);
        }
        writer.WriteInt32(AddOffset);
        writer.WriteInt32(Limit);
        if (MaxPosition is not null)
        {
            MaxPosition.Write(writer);
        }
        if (MinPosition is not null)
        {
            MinPosition.Write(writer);
        }
        writer.WriteInt64(Hash);
    }
}

public sealed class FeedReadFeedFunc : ITLMethod<IUpdates>
{
    public uint ConstructorId => 0xb436c1ffu;
    public int FilterId { get; set; }
    public IFeedPosition MaxPosition { get; set; } = null!;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(FilterId);
        MaxPosition.Write(writer);
    }
}

public sealed class FeedGetForYouFunc : ITLMethod<IFeedForYouFeed>
{
    public uint ConstructorId => 0x33b8e5ebu;
    public bool Refresh { get; set; }
    public string? Query { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Refresh) flags |= 1 << 1;
        if (Query is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Query is not null)
        {
            writer.WriteString(Query);
        }
        writer.WriteInt32(Limit);
    }
}

public sealed class FeedGetInterestCategoriesFunc : ITLMethod<IFeedInterestCategories>
{
    public uint ConstructorId => 0xba7a1dbau;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class FeedSetInterestCategoriesFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x9f2958dcu;
    public List<int> CategoryIds { get; set; } = [];

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(CategoryIds.Count);
        foreach (var item_0 in CategoryIds)
        {
            writer.WriteInt32(item_0);
        }
    }
}

public sealed class FeedLikePostFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1b4b627eu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class FeedDislikePostFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x4d70175cu;
    public IInputPeer Peer { get; set; } = null!;
    public int MsgId { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteInt32(MsgId);
    }
}

public sealed class FeedGetSponsoredMessagesFunc : ITLMethod<IMessagesSponsoredMessages>
{
    public uint ConstructorId => 0x87af16d4u;
    public bool ForYou { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (ForYou) flags |= 1 << 0;
        writer.WriteInt32(flags);
    }
}

public sealed class FeedGetSettingsFunc : ITLMethod<IFeedSettings>
{
    public uint ConstructorId => 0xc840bdc7u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class FeedSetSelectedTabFunc : ITLMethod<IFeedSettings>
{
    public uint ConstructorId => 0xfc22dbd8u;
    public bool OpenAdded { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBool(OpenAdded);
    }
}

public sealed class FeedSetExpandedViewFunc : ITLMethod<IFeedSettings>
{
    public uint ConstructorId => 0xd09bf9b7u;
    public bool ExpandedView { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteBool(ExpandedView);
    }
}

public sealed class FeedSetForYouSettingsFunc : ITLMethod<IFeedSettings>
{
    public uint ConstructorId => 0xde270467u;
    public string? TranslateToLang { get; set; }
    public List<string>? DoNotTranslateLangs { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (TranslateToLang is not null) flags |= 1 << 0;
        if (DoNotTranslateLangs is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        if (TranslateToLang is not null)
        {
            writer.WriteString(TranslateToLang);
        }
        if (DoNotTranslateLangs is not null)
        {
            writer.WriteUInt32(0x1cb5c415u);
            writer.WriteInt32(DoNotTranslateLangs.Count);
            foreach (var item_0 in DoNotTranslateLangs)
            {
                writer.WriteString(item_0);
            }
        }
    }
}

public sealed class FeedTranslatePostsFunc : ITLMethod<IMessagesTranslatedText>
{
    public uint ConstructorId => 0xe6d7795eu;
    public List<IInputFeedPost> Posts { get; set; } = [];
    public string ToLang { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Posts.Count);
        foreach (var item_0 in Posts)
        {
            item_0.Write(writer);
        }
        writer.WriteString(ToLang);
    }
}

public sealed class FeedGetHiddenChannelsFunc : ITLMethod<IFeedHiddenChannels>
{
    public uint ConstructorId => 0xed7bf82bu;
    public string? Query { get; set; }
    public string Offset { get; set; } = string.Empty;
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Query is not null) flags |= 1 << 0;
        writer.WriteInt32(flags);
        if (Query is not null)
        {
            writer.WriteString(Query);
        }
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed class FeedSetChannelHiddenFunc : ITLMethod<bool>
{
    public uint ConstructorId => 0x1e9646f1u;
    public IInputChannel Channel { get; set; } = null!;
    public bool Hidden { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Channel.Write(writer);
        writer.WriteBool(Hidden);
    }
}

public sealed class AgentGetProvidersFunc : ITLMethod<IAgentProviders>
{
    public uint ConstructorId => 0xce0e7413u;
    public long Hash { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Hash);
    }
}

public sealed class AgentGetSettingsFunc : ITLMethod<IAgentSettings>
{
    public uint ConstructorId => 0xfb0f9757u;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
    }
}

public sealed class AgentGetModelsFunc : ITLMethod<IAgentModels>
{
    public uint ConstructorId => 0xe8d52912u;
    public string Provider { get; set; } = string.Empty;
    public string? Query { get; set; }
    public string? Offset { get; set; }
    public int Limit { get; set; }

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Query is not null) flags |= 1 << 0;
        if (Offset is not null) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteString(Provider);
        if (Query is not null)
        {
            writer.WriteString(Query);
        }
        if (Offset is not null)
        {
            writer.WriteString(Offset);
        }
        writer.WriteInt32(Limit);
    }
}

public sealed class AgentSetModelFunc : ITLMethod<IAgentSettings>
{
    public uint ConstructorId => 0x217e5447u;
    public string Model { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Model);
    }
}

public sealed class AgentSetEffortFunc : ITLMethod<IAgentSettings>
{
    public uint ConstructorId => 0x78f1d2c7u;
    public string Effort { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Effort);
    }
}

public sealed class AgentConnectFunc : ITLMethod<IAgentSettings>
{
    public uint ConstructorId => 0xff2471ecu;
    public string Provider { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Provider);
        writer.WriteString(Key);
    }
}

public sealed class AgentDisconnectFunc : ITLMethod<IAgentSettings>
{
    public uint ConstructorId => 0x9abcf719u;
    public string Provider { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Provider);
    }
}

public sealed class AgentSetActiveProviderFunc : ITLMethod<IAgentSettings>
{
    public uint ConstructorId => 0xbcb25188u;
    public string Provider { get; set; } = string.Empty;

    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Provider);
    }
}
