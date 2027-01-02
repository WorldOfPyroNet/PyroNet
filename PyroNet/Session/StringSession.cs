using System.Buffers.Binary;
using System.Text;

namespace PyroNet.Session;

/// <summary>
/// Serializes and deserializes MTProto sessions as URL-safe Base64 strings.
/// </summary>
public static class StringSession
{
    private const byte CurrentVersion = 2;

    public static string Export(MtProtoSession session)
    {
        if (session.AuthKey.Length != 256)
            throw new InvalidOperationException("Cannot export a StringSession without a valid 256-byte auth_key.");

        var addrBytes = Encoding.UTF8.GetBytes(session.ServerAddress);
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true);

        bw.Write(CurrentVersion);
        bw.Write(session.DcId);
        bw.Write((ushort)session.Port);
        bw.Write((byte)addrBytes.Length);
        bw.Write(addrBytes);
        bw.Write(session.AuthKeyId);
        bw.Write(session.Salt);
        bw.Write(session.AuthKey);
        bw.Flush();

        return Convert.ToBase64String(ms.ToArray())
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public static MtProtoSession Import(string sessionString)
    {
        if (string.IsNullOrWhiteSpace(sessionString))
            throw new ArgumentException("Session string cannot be empty.", nameof(sessionString));

        var b64 = sessionString.Trim().Replace('-', '+').Replace('_', '/');
        switch (b64.Length % 4)
        {
            case 2: b64 += "=="; break;
            case 3: b64 += "="; break;
        }

        var raw = Convert.FromBase64String(b64);
        using var ms = new MemoryStream(raw);
        using var br = new BinaryReader(ms, Encoding.UTF8, leaveOpen: true);

        var version = br.ReadByte();
        if (version != CurrentVersion)
            throw new NotSupportedException($"Unsupported StringSession version: {version}");

        var dcId = br.ReadUInt16();
        var port = br.ReadUInt16();
        var addrLen = br.ReadByte();
        var addr = Encoding.UTF8.GetString(br.ReadBytes(addrLen));
        var authKeyId = br.ReadInt64();
        var salt = br.ReadInt64();
        var authKey = br.ReadBytes(256);

        if (authKey.Length != 256)
            throw new InvalidDataException("Invalid StringSession auth_key length.");

        return new MtProtoSession
        {
            DcId = dcId,
            Port = port,
            ServerAddress = addr,
            AuthKeyId = authKeyId,
            Salt = salt,
            AuthKey = authKey,
        };
    }
}
