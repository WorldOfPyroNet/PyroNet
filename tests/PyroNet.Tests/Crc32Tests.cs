using PyroNet.Crypto;
using Xunit;

namespace PyroNet.Tests;

public class Crc32Tests
{
    [Theory]
    [InlineData("", 0x00000000u)]
    [InlineData("a", 0xE8B7BE43u)]
    [InlineData("abc", 0x352441C2u)]
    [InlineData("123456789", 0xCBF43926u)]
    [InlineData("The quick brown fox jumps over the lazy dog", 0x414FA339u)]
    public void Computes_known_values(string text, uint expected) => Assert.Equal(expected, Crc32.Compute(text));

    // Binary input, including bytes that text cases don't reach.
    [Theory]
    [InlineData(0x00, 0x190A55ADu)]
    [InlineData(0xFF, 0xFF6CAB0Bu)]
    public void Computes_known_values_for_binary_data(byte value, uint expected)
    {
        var bytes = new byte[32];
        Array.Fill(bytes, value);

        Assert.Equal(expected, Crc32.Compute(bytes));
    }

    [Fact]
    public void String_overload_uses_utf8() => Assert.Equal(Crc32.Compute("héllo €"u8), Crc32.Compute("héllo €"));

    [Fact]
    public void Respects_span_bounds()
    {
        var bytes = "xx123456789yy"u8.ToArray();
        Assert.Equal(0xCBF43926u, Crc32.Compute(bytes.AsSpan(2, 9)));
    }

    [Fact]
    public void Append_matches_Compute_at_every_split()
    {
        var bytes = "123456789"u8.ToArray();

        for (var split = 0; split <= bytes.Length; split++)
        {
            var state = Crc32.Append(0xffffffffu, bytes.AsSpan(0, split));
            state = Crc32.Append(state, bytes.AsSpan(split));

            Assert.Equal(0xCBF43926u, ~state);
        }
    }

    [Fact]
    public void Append_with_empty_input_keeps_state() => Assert.Equal(0x12345678u, Crc32.Append(0x12345678u, ReadOnlySpan<byte>.Empty));
}