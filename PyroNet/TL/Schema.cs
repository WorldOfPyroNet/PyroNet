namespace PyroNet.TL;

public interface ITLObject
{
    uint ConstructorId { get; }
    void Write(TLWriter writer);
}

public interface ITLMethod<TResponse> : ITLObject
{
}

public static class TelegramLayer
{
    // Latest Telegram MTProto TL Layer
    public const int Current = 198;
}

public sealed record InputPeerEmpty : ITLObject
{
    public uint ConstructorId => 0x7f3b18eau;
    public void Write(TLWriter writer) => writer.WriteUInt32(ConstructorId);
}

public sealed record InputPeerUser(long UserId, long AccessHash) : ITLObject
{
    public uint ConstructorId => 0xdde8a54cu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(UserId);
        writer.WriteInt64(AccessHash);
    }
}

public sealed record InputPeerChannel(long ChannelId, long AccessHash) : ITLObject
{
    public uint ConstructorId => 0x27bcbbfcu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(ChannelId);
        writer.WriteInt64(AccessHash);
    }
}

public sealed record InputGroupCall(long Id, long AccessHash) : ITLObject
{
    public uint ConstructorId => 0xd8aa840fu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Id);
        writer.WriteInt64(AccessHash);
    }
}

public sealed record InputPhoneCall(long Id, long AccessHash) : ITLObject
{
    public uint ConstructorId => 0x1e36fdedu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt64(Id);
        writer.WriteInt64(AccessHash);
    }
}

public sealed record DataJson(string Data) : ITLObject
{
    public uint ConstructorId => 0x7d748d04u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(Data);
    }
}

public sealed record AuthImportBotAuthorization(int ApiId, string ApiHash, string BotAuthToken) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0x67a3ff2cu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(0); // flags
        writer.WriteInt32(ApiId);
        writer.WriteString(ApiHash);
        writer.WriteString(BotAuthToken);
    }
}

public sealed record UpdatesGetState : ITLMethod<UpdateState>
{
    public uint ConstructorId => 0xedd4882au;
    public void Write(TLWriter writer) => writer.WriteUInt32(ConstructorId);
}

public sealed record UpdatesGetDifference(int Pts, int Date, int Qts) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0x19c2f763u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(0); // flags
        writer.WriteInt32(Pts);
        writer.WriteInt32(Date);
        writer.WriteInt32(Qts);
    }
}

public sealed record PhoneJoinGroupCall(
    InputGroupCall Call,
    ITLObject JoinAs,
    DataJson Params,
    bool Muted = false,
    bool VideoStopped = true) : ITLMethod<string>
{
    public uint ConstructorId => 0xb132ff7bu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Muted) flags |= 1 << 0;
        if (VideoStopped) flags |= 1 << 2;
        writer.WriteInt32(flags);
        Call.Write(writer);
        JoinAs.Write(writer);
        Params.Write(writer);
    }
}

public sealed record PhoneLeaveGroupCall(InputGroupCall Call, int Source) : ITLMethod<bool>
{
    public uint ConstructorId => 0x500377f9u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteObject(Call);
        writer.WriteInt32(Source);
    }
}

public sealed record PhoneSendSignalingData(InputPhoneCall Peer, byte[] Data) : ITLMethod<bool>
{
    public uint ConstructorId => 0xff7a9383u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBytes(Data);
    }
}

public sealed record MessagesSendMessage(ITLObject Peer, string Message, long RandomId) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0x983f9745u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(0); // flags
        Peer.Write(writer);
        writer.WriteString(Message);
        writer.WriteInt64(RandomId);
    }
}

public sealed record UpdateState(int Pts, int Qts, int Date, int Seq);

public abstract record TelegramUpdate;
public sealed record NewMessageUpdate(long ChatId, long SenderId, string Text) : TelegramUpdate;
public sealed record GroupCallUpdate(long ChatId, InputGroupCall Call, bool Discarded) : TelegramUpdate;
public sealed record PhoneCallSignalingUpdate(long CallId, byte[] Data) : TelegramUpdate;
