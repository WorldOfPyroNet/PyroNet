using System.Text;

namespace PyroNet.Crypto;

public static class Crc32
{
    private const uint Poly = 0xedb88320u;
        
    private static readonly uint[] Table = GenerateTable();

    private static uint[] GenerateTable()
    {
        var table = new uint[256];

        for (var i = 0u; i < table.Length; ++i)
        {
            var crc = i;
            
            for (var j = 0; j < 8; j++)
            {
                crc = (crc & 1) != 0 ? Poly ^ (crc >> 1) : crc >> 1;
            }
            
            table[i] = crc;
        }

        return table;
    }

    public static uint Compute(string text) => Compute(Encoding.UTF8.GetBytes(text));
    
    public static uint Compute(byte[] bytes) => ~bytes.Aggregate(0xffffffffu, (current, b) => Table[(current ^ b) & 0xff] ^ (current >> 8));
    public static uint Compute(Span<byte> bytes) => Compute(bytes.ToArray());
}