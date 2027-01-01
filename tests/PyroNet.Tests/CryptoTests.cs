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

    [Fact]
    public void SrpHelper_ComputeCheck_Generates256ByteA_And_32ByteM1()
    {
        var p = new byte[256];
        p[0] = 0xC7;
        p[^1] = 0x0B;
        var b = new byte[256];
        b[0] = 0x12;
        b[^1] = 0x05;

        var pwd = new PyroNet.TL.Schema.AccountPassword
        {
            HasPassword = true,
            SrpId = 99887766L,
            SrpB = b,
            CurrentAlgo = new PyroNet.TL.Schema.PasswordKdfAlgoSHA256SHA256PBKDF2HMACSHA512iter100000SHA256ModPow
            {
                Salt1 = [1, 2, 3, 4],
                Salt2 = [5, 6, 7, 8],
                G = 3,
                P = p,
            },
        };

        var srp = SrpHelper.ComputeCheck(pwd, "test_password");
        Assert.Equal(99887766L, srp.SrpId);
        Assert.Equal(256, srp.A.Length);
        Assert.Equal(32, srp.M1.Length);
    }

    [Fact]
    public void FactorizePQ_SplitsSemiprimesCorrectly()
    {
        // Typical 63-bit Telegram resPQ semiprime (2147483647 * 2147483659)
        var pExpected = new System.Numerics.BigInteger(2147483647);
        var qExpected = new System.Numerics.BigInteger(2147483659);
        var (p, q) = AuthKeyGenerator.FactorizePQ(pExpected * qExpected);

        Assert.Equal(pExpected, p);
        Assert.Equal(qExpected, q);
        Assert.Throws<ArgumentOutOfRangeException>(() => AuthKeyGenerator.FactorizePQ(1));
    }
}
