using System.Buffers.Binary;
using System.Text;

namespace PyroNet.TL;

public sealed class TLWriter
{
    private readonly MemoryStream _ms = new();

    public void WriteInt32(int value)
    {
        Span<byte> buf = stackalloc byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(buf, value);
        _ms.Write(buf);
    }

    public void WriteUInt32(uint value)
    {
        Span<byte> buf = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(buf, value);
        _ms.Write(buf);
    }

    public void WriteInt64(long value)
    {
        Span<byte> buf = stackalloc byte[8];
        BinaryPrimitives.WriteInt64LittleEndian(buf, value);
        _ms.Write(buf);
    }

    public void WriteDouble(double value)
    {
        Span<byte> buf = stackalloc byte[8];
        BinaryPrimitives.WriteDoubleLittleEndian(buf, value);
        _ms.Write(buf);
    }

    public void WriteBool(bool value) => WriteUInt32(value ? 0x997275b5u : 0xbc799737u);

    public void WriteRaw(ReadOnlySpan<byte> data) => _ms.Write(data);

    public void WriteBytes(ReadOnlySpan<byte> data)
    {
        int totalLen;
        if (data.Length < 254)
        {
            _ms.WriteByte((byte)data.Length);
            _ms.Write(data);
            totalLen = 1 + data.Length;
        }
        else
        {
            _ms.WriteByte(254);
            _ms.WriteByte((byte)(data.Length & 0xFF));
            _ms.WriteByte((byte)((data.Length >> 8) & 0xFF));
            _ms.WriteByte((byte)((data.Length >> 16) & 0xFF));
            _ms.Write(data);
            totalLen = 4 + data.Length;
        }

        var pad = (4 - (totalLen % 4)) % 4;
        for (var i = 0; i < pad; i++) _ms.WriteByte(0);
    }

    public void WriteString(string value) => WriteBytes(Encoding.UTF8.GetBytes(value));

    public void WriteObject(ITLObject obj) => obj.Write(this);

    public byte[] ToArray() => _ms.ToArray();
}

public sealed class TLReader
{
    private readonly byte[] _data;
    private int _pos;

    public TLReader(byte[] data) => _data = data;

    public int Remaining => _data.Length - _pos;

    public int ReadInt32()
    {
        var v = BinaryPrimitives.ReadInt32LittleEndian(_data.AsSpan(_pos, 4));
        _pos += 4;
        return v;
    }

    public uint ReadUInt32()
    {
        var v = BinaryPrimitives.ReadUInt32LittleEndian(_data.AsSpan(_pos, 4));
        _pos += 4;
        return v;
    }

    public long ReadInt64()
    {
        var v = BinaryPrimitives.ReadInt64LittleEndian(_data.AsSpan(_pos, 8));
        _pos += 8;
        return v;
    }

    public double ReadDouble()
    {
        var v = BinaryPrimitives.ReadDoubleLittleEndian(_data.AsSpan(_pos, 8));
        _pos += 8;
        return v;
    }

    public bool ReadBool() => ReadUInt32() switch
    {
        0x997275b5u => true,
        0xbc799737u => false,
        var id => throw new InvalidDataException($"Invalid TL bool constructor: 0x{id:x8}"),
    };

    public byte[] ReadBytes()
    {
        var first = _data[_pos++];
        int len;
        int header;
        if (first < 254)
        {
            len = first;
            header = 1;
        }
        else
        {
            len = _data[_pos] | (_data[_pos + 1] << 8) | (_data[_pos + 2] << 16);
            _pos += 3;
            header = 4;
        }

        var result = _data.AsSpan(_pos, len).ToArray();
        _pos += len;
        var pad = (4 - ((header + len) % 4)) % 4;
        _pos += pad;
        return result;
    }

    public string ReadString() => Encoding.UTF8.GetString(ReadBytes());

    public byte[] ReadRaw(int count)
    {
        var result = _data.AsSpan(_pos, count).ToArray();
        _pos += count;
        return result;
    }
}
