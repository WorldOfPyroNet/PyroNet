using System.Security.Cryptography;
using PyroNet.Crypto;
using Xunit;

namespace PyroNet.Tests;

public class CryptoTests
{
    [Fact]
    public void AesIge_EncryptDecrypt_RoundTrip()
    {
        var key = RandomNumberGenerator.GetBytes(32);
        var iv = RandomNumberGenerator.GetBytes(32);
        var plaintext = RandomNumberGenerator.GetBytes(64);

        var encrypted = MtProtoCrypto.AesIgeEncrypt(plaintext, key, iv);
        Assert.NotEqual(plaintext, encrypted);

        var decrypted = MtProtoCrypto.AesIgeDecrypt(encrypted, key, iv);
        Assert.Equal(plaintext, decrypted);
    }

    [Fact]
    public void DeriveKeys_IsDeterministic()
    {
        var authKey = RandomNumberGenerator.GetBytes(256);
        var msgKey = RandomNumberGenerator.GetBytes(16);

        var (k1, iv1) = MtProtoCrypto.DeriveKeys(authKey, msgKey, x: 0);
        var (k2, iv2) = MtProtoCrypto.DeriveKeys(authKey, msgKey, x: 0);

        Assert.Equal(32, k1.Length);
        Assert.Equal(32, iv1.Length);
        Assert.Equal(k1, k2);
        Assert.Equal(iv1, iv2);
    }
}
