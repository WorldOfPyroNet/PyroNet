using PyroNet.TL;
using Xunit;

namespace PyroNet.Tests;

public class CodecTests
{
    [Fact]
    public void Primitives_RoundTrip()
    {
        var writer = new TLWriter();
        writer.WriteInt32(-42);
        writer.WriteUInt32(0xdeadbeefu);
        writer.WriteInt64(123456789012345L);
        writer.WriteDouble(3.14159265);
        writer.WriteBool(true);
        writer.WriteBool(false);
        writer.WriteString("PyroNet MTProto");

        var shortBytes = new byte[] { 1, 2, 3, 4, 5 };
        var longBytes = Enumerable.Range(0, 300).Select(i => (byte)(i & 0xFF)).ToArray();
        writer.WriteBytes(shortBytes);
        writer.WriteBytes(longBytes);

        var reader = new TLReader(writer.ToArray());
        Assert.Equal(-42, reader.ReadInt32());
        Assert.Equal(0xdeadbeefu, reader.ReadUInt32());
        Assert.Equal(123456789012345L, reader.ReadInt64());
        Assert.Equal(3.14159265, reader.ReadDouble(), 6);
        Assert.True(reader.ReadBool());
        Assert.False(reader.ReadBool());
        Assert.Equal("PyroNet MTProto", reader.ReadString());
        Assert.Equal(shortBytes, reader.ReadBytes());
        Assert.Equal(longBytes, reader.ReadBytes());
        Assert.Equal(0, reader.Remaining);
    }
}
