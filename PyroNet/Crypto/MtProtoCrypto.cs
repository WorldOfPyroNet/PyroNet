using System.Security.Cryptography;

namespace PyroNet.Crypto;

/// <summary>
/// MTProto 2.0 AES-256-IGE and message key (msg_key) derivation helpers.
/// </summary>
public static class MtProtoCrypto
{
    public static byte[] AesIgeEncrypt(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> key, ReadOnlySpan<byte> iv)
    {
        if (key.Length != 32) throw new ArgumentException("AES-256 key must be 32 bytes.", nameof(key));
        if (iv.Length != 32) throw new ArgumentException("IGE IV must be 32 bytes.", nameof(iv));
        if (plaintext.Length % 16 != 0) throw new ArgumentException("Plaintext length must be a multiple of 16 bytes.", nameof(plaintext));

        using var aes = Aes.Create();
        aes.Key = key.ToArray();
        aes.Mode = CipherMode.ECB;
        aes.Padding = PaddingMode.None;
        using var encryptor = aes.CreateEncryptor();

        var output = new byte[plaintext.Length];
        Span<byte> iv1 = stackalloc byte[16];
        Span<byte> iv2 = stackalloc byte[16];
        iv[..16].CopyTo(iv1);
        iv[16..32].CopyTo(iv2);

        Span<byte> block = stackalloc byte[16];
        var encBlock = new byte[16];
        var inBlock = new byte[16];

        for (var offset = 0; offset < plaintext.Length; offset += 16)
        {
            var p = plaintext.Slice(offset, 16);
            for (var i = 0; i < 16; i++)
                inBlock[i] = (byte)(p[i] ^ iv1[i]);

            encryptor.TransformBlock(inBlock, 0, 16, encBlock, 0);

            for (var i = 0; i < 16; i++)
                block[i] = (byte)(encBlock[i] ^ iv2[i]);

            block.CopyTo(output.AsSpan(offset, 16));
            block.CopyTo(iv1);
            p.CopyTo(iv2);
        }

        return output;
    }

    public static byte[] AesIgeDecrypt(ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> key, ReadOnlySpan<byte> iv)
    {
        if (key.Length != 32) throw new ArgumentException("AES-256 key must be 32 bytes.", nameof(key));
        if (iv.Length != 32) throw new ArgumentException("IGE IV must be 32 bytes.", nameof(iv));
        if (ciphertext.Length % 16 != 0) throw new ArgumentException("Ciphertext length must be a multiple of 16 bytes.", nameof(ciphertext));

        using var aes = Aes.Create();
        aes.Key = key.ToArray();
        aes.Mode = CipherMode.ECB;
        aes.Padding = PaddingMode.None;
        using var decryptor = aes.CreateDecryptor();

        var output = new byte[ciphertext.Length];
        Span<byte> iv1 = stackalloc byte[16];
        Span<byte> iv2 = stackalloc byte[16];
        iv[..16].CopyTo(iv1);
        iv[16..32].CopyTo(iv2);

        Span<byte> block = stackalloc byte[16];
        var decBlock = new byte[16];
        var inBlock = new byte[16];

        for (var offset = 0; offset < ciphertext.Length; offset += 16)
        {
            var c = ciphertext.Slice(offset, 16);
            for (var i = 0; i < 16; i++)
                inBlock[i] = (byte)(c[i] ^ iv2[i]);

            decryptor.TransformBlock(inBlock, 0, 16, decBlock, 0);

            for (var i = 0; i < 16; i++)
                block[i] = (byte)(decBlock[i] ^ iv1[i]);

            block.CopyTo(output.AsSpan(offset, 16));
            c.CopyTo(iv1);
            block.CopyTo(iv2);
        }

        return output;
    }

    /// <summary>
    /// MTProto 2.0 KDF: derives (aes_key, aes_iv) from auth_key and msg_key.
    /// x = 0 for client -> server, x = 8 for server -> client.
    /// </summary>
    public static (byte[] AesKey, byte[] AesIv) DeriveKeys(ReadOnlySpan<byte> authKey, ReadOnlySpan<byte> msgKey, int x)
    {
        Span<byte> aInput = stackalloc byte[16 + 36];
        msgKey[..16].CopyTo(aInput);
        authKey.Slice(x, 36).CopyTo(aInput[16..]);
        var sha256A = SHA256.HashData(aInput);

        Span<byte> bInput = stackalloc byte[36 + 16];
        authKey.Slice(40 + x, 36).CopyTo(bInput);
        msgKey[..16].CopyTo(bInput[36..]);
        var sha256B = SHA256.HashData(bInput);

        var aesKey = new byte[32];
        sha256A.AsSpan(0, 8).CopyTo(aesKey.AsSpan(0, 8));
        sha256B.AsSpan(8, 16).CopyTo(aesKey.AsSpan(8, 16));
        sha256A.AsSpan(24, 8).CopyTo(aesKey.AsSpan(24, 8));

        var aesIv = new byte[32];
        sha256B.AsSpan(0, 8).CopyTo(aesIv.AsSpan(0, 8));
        sha256A.AsSpan(8, 16).CopyTo(aesIv.AsSpan(8, 16));
        sha256B.AsSpan(24, 8).CopyTo(aesIv.AsSpan(24, 8));

        return (aesKey, aesIv);
    }

    public static byte[] ComputeMsgKey(ReadOnlySpan<byte> authKey, ReadOnlySpan<byte> plaintextWithPadding, int x)
    {
        var input = new byte[32 + plaintextWithPadding.Length];
        authKey.Slice(88 + x, 32).CopyTo(input);
        plaintextWithPadding.CopyTo(input.AsSpan(32));
        var hash = SHA256.HashData(input);
        return hash.AsSpan(8, 16).ToArray();
    }
}
