namespace PyroNet.TL;

// Auth methods
public sealed record AuthSendCode(string PhoneNumber, int ApiId, string ApiHash) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0xa677244fu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteString(PhoneNumber);
        writer.WriteInt32(ApiId);
        writer.WriteString(ApiHash);
        writer.WriteUInt32(0xad007be9u); // codeSettings#ad007be9
        writer.WriteInt32(0);
    }
}

public sealed record AuthSignIn(string PhoneNumber, string PhoneCodeHash, string PhoneCode) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0x8d52a951u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(1); // flags: phone_code present
        writer.WriteString(PhoneNumber);
        writer.WriteString(PhoneCodeHash);
        writer.WriteString(PhoneCode);
    }
}

// Users & Chats methods
public sealed record UsersGetFullUser(ITLObject Id) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0xb60f5918u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Id.Write(writer);
    }
}

public sealed record MessagesGetDialogs(int Limit = 20, int OffsetDate = 0) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0xa0f4cb4fu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(0); // flags
        writer.WriteInt32(OffsetDate);
        writer.WriteInt32(0); // offset_id
        new InputPeerEmpty().Write(writer);
        writer.WriteInt32(Limit);
        writer.WriteInt64(0); // hash
    }
}

public sealed record MessagesEditMessage(ITLObject Peer, int Id, string Message) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0xdfd14005u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(1 << 11); // flags: message present
        Peer.Write(writer);
        writer.WriteInt32(Id);
        writer.WriteString(Message);
    }
}

public sealed record MessagesDeleteMessages(int[] Ids, bool Revoke = true) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0xe58e95d2u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Revoke ? 1 : 0);
        writer.WriteUInt32(0x1cb5c415u);
        writer.WriteInt32(Ids.Length);
        foreach (var id in Ids) writer.WriteInt32(id);
    }
}

public sealed record MessagesAnswerCallbackQuery(long QueryId, string? Text = null, bool ShowAlert = false) : ITLMethod<bool>
{
    public uint ConstructorId => 0xe831c492u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Text is not null) flags |= 1 << 0;
        if (ShowAlert) flags |= 1 << 1;
        writer.WriteInt32(flags);
        writer.WriteInt64(QueryId);
        if (Text is not null) writer.WriteString(Text);
    }
}

// Group Call methods
public sealed record PhoneCreateGroupCall(ITLObject Peer, int RandomId, string? Title = null) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0x48cdc6d8u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Title is not null ? 1 << 0 : 0);
        Peer.Write(writer);
        writer.WriteInt32(RandomId);
        if (Title is not null) writer.WriteString(Title);
    }
}

public sealed record PhoneGetGroupParticipants(InputGroupCall Call, int Limit = 100, string Offset = "") : ITLMethod<byte[]>
{
    public uint ConstructorId => 0xc558d8abu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Call.Write(writer);
        writer.WriteUInt32(0x1cb5c415u); // ids: vector<InputPeer>
        writer.WriteInt32(0);
        writer.WriteUInt32(0x1cb5c415u); // sources: vector<int>
        writer.WriteInt32(0);
        writer.WriteString(Offset);
        writer.WriteInt32(Limit);
    }
}

public sealed record PhoneEditGroupCallParticipant(InputGroupCall Call, ITLObject Participant, bool? Muted = null, int? Volume = null) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0xa5273ebau;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        var flags = 0;
        if (Muted.HasValue) flags |= 1 << 0;
        if (Volume.HasValue) flags |= 1 << 1;
        writer.WriteInt32(flags);
        Call.Write(writer);
        Participant.Write(writer);
        if (Muted.HasValue) writer.WriteBool(Muted.Value);
        if (Volume.HasValue) writer.WriteInt32(Volume.Value);
    }
}

// P2P Call methods
public sealed record PhoneGetCallConfig : ITLMethod<DataJson>
{
    public uint ConstructorId => 0x55451fa9u;
    public void Write(TLWriter writer) => writer.WriteUInt32(ConstructorId);
}

public sealed record PhoneRequestCall(ITLObject UserId, int RandomId, byte[] GAHash, PhoneCallProtocol Protocol, bool Video = false) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0x42ff96edu;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Video ? 1 << 0 : 0);
        UserId.Write(writer);
        writer.WriteInt32(RandomId);
        writer.WriteBytes(GAHash);
        Protocol.Write(writer);
    }
}

public sealed record PhoneAcceptCall(InputPhoneCall Peer, byte[] GB, PhoneCallProtocol Protocol) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0x3bd2b4a0u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBytes(GB);
        Protocol.Write(writer);
    }
}

public sealed record PhoneConfirmCall(InputPhoneCall Peer, byte[] GA, long KeyFingerprint, PhoneCallProtocol Protocol) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0x2efe1722u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        Peer.Write(writer);
        writer.WriteBytes(GA);
        writer.WriteInt64(KeyFingerprint);
        Protocol.Write(writer);
    }
}

public sealed record PhoneDiscardCall(InputPhoneCall Peer, int Duration, long ConnectionId, bool Video = false) : ITLMethod<byte[]>
{
    public uint ConstructorId => 0xb2cbc1c0u;
    public void Write(TLWriter writer)
    {
        writer.WriteUInt32(ConstructorId);
        writer.WriteInt32(Video ? 1 << 0 : 0);
        Peer.Write(writer);
        writer.WriteInt32(Duration);
        writer.WriteUInt32(0xe0954fb8u); // phoneCallDiscardReasonHangup
        writer.WriteInt64(ConnectionId);
    }
}
