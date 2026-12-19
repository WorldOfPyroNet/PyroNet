namespace PyroNet.TL;

public enum ChatType
{
    Private,
    Bot,
    Group,
    Supergroup,
    Channel,
}

public sealed record User(
    long Id,
    long AccessHash,
    string FirstName,
    string? LastName = null,
    string? Username = null,
    bool IsBot = false,
    bool IsSelf = false);

public sealed record Chat(
    long Id,
    ChatType Type,
    string Title,
    string? Username = null,
    long AccessHash = 0);

public sealed record Message(
    int Id,
    Chat Chat,
    User? FromUser,
    string Text,
    DateTimeOffset Date,
    int? ReplyToMessageId = null,
    bool IsOutgoing = false,
    bool HasMedia = false);

public sealed record CallbackQuery(
    long Id,
    User FromUser,
    Message? Message,
    string Data);

public sealed record PhoneCallProtocol(
    bool UdpP2p,
    bool UdpReflector,
    int MinLayer,
    int MaxLayer,
    string[] LibraryVersions) : ITLObject
{
    public uint ConstructorId => 0xfc878fc8u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (UdpP2p) flags |= 1 << 0;
        if (UdpReflector) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteInt32(MinLayer);
        writer.WriteInt32(MaxLayer);
        writer.WriteUInt32(0x1cb5c415u); // vector
        writer.WriteInt32(LibraryVersions.Length);
        foreach (var v in LibraryVersions) writer.WriteString(v);
    }
}

public sealed record InputPeerChat(long ChatId) : ITLObject
{
    public uint ConstructorId => 0x35a95cb9u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ChatId);
    }
}

public sealed record InputPeerSelf : ITLObject
{
    public uint ConstructorId => 0x7da07ec9u;
    public void Write(TLWriter writer) => writer.WriteUInt32(ConstructorId);
}

public sealed record PhoneCallDiscardedUpdate(long CallId, string Reason) : TelegramUpdate;
public sealed record PhoneCallRequestedUpdate(long CallId, long AccessHash, long AdminId, byte[] GAHash, PhoneCallProtocol Protocol) : TelegramUpdate;
public sealed record PhoneCallAcceptedUpdate(long CallId, long AccessHash, byte[] GB, PhoneCallProtocol Protocol) : TelegramUpdate;
public sealed record CallbackQueryUpdate(CallbackQuery Query) : TelegramUpdate;
