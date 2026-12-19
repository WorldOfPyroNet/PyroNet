using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using PyroNet.TL.Schema;

namespace PyroNet.Crypto;

internal static class SrpHelper
{
    public static InputCheckPasswordSRP ComputeCheck(AccountPassword accountPassword, string password)
    {
        if (accountPassword.CurrentAlgo is not PasswordKdfAlgoSHA256SHA256PBKDF2HMACSHA512iter100000SHA256ModPow algo)
            throw new NotSupportedException("Unsupported 2FA KDF algorithm.");

        if (accountPassword.SrpB is null || accountPassword.SrpId is null)
            throw new InvalidOperationException("Missing SRP parameters from account.getPassword.");

        // Telegram 2FA uses SRP-6a with SHA256 + PBKDF2-HMAC-SHA512 (100,000 iterations).
        var passwordBytes = Encoding.UTF8.GetBytes(password);
        var pBytes = Pad256(algo.P);
        var gBytes = Pad256(BigIntegerToBigEndian(new BigInteger(algo.G)));

        var p = new BigInteger(algo.P, isUnsigned: true, isBigEndian: true);
        var g = new BigInteger(algo.G);
        var b = new BigInteger(accountPassword.SrpB, isUnsigned: true, isBigEndian: true);
        if (b <= 0 || b >= p)
            throw new InvalidOperationException("Invalid SRP B value.");

        var k = new BigInteger(Sha256(Concat(pBytes, gBytes)), isUnsigned: true, isBigEndian: true);

        // Derive password verifier x = PH2(password, salt1, salt2) and v = g^x mod p.
        var ph1 = Sh(Sh(passwordBytes, algo.Salt1), algo.Salt2);
        var pbkdf2 = Rfc2898DeriveBytes.Pbkdf2(ph1, algo.Salt1, 100000, HashAlgorithmName.SHA512, 64);
        var ph2 = Sh(pbkdf2, algo.Salt2);
        var x = new BigInteger(ph2, isUnsigned: true, isBigEndian: true);

        var v = BigInteger.ModPow(g, x, p);

        // Ephemeral client keypair (a, A) and shared session key K = H(S).
        var aBytes = RandomNumberGenerator.GetBytes(256);
        var a = new BigInteger(aBytes, isUnsigned: true, isBigEndian: true);
        var aPub = BigInteger.ModPow(g, a, p);
        var aPubBytes = Pad256(BigIntegerToBigEndian(aPub));
        var bPubBytes = Pad256(accountPassword.SrpB);

        var u = new BigInteger(Sha256(Concat(aPubBytes, bPubBytes)), isUnsigned: true, isBigEndian: true);
        if (u == 0)
            throw new InvalidOperationException("Invalid SRP u value.");

        var kv = (k * v) % p;
        var t = (b - kv) % p;
        if (t < 0)
            t += p;

        var s = BigInteger.ModPow(t, a + u * x, p);
        var kKey = Sha256(Pad256(BigIntegerToBigEndian(s)));

        var pHash = Sha256(pBytes);
        var gHash = Sha256(gBytes);
        var pgXor = new byte[32];
        for (var i = 0; i < 32; i++)
            pgXor[i] = (byte)(pHash[i] ^ gHash[i]);

        var m1 = Sha256(Concat(
            pgXor,
            Sha256(algo.Salt1),
            Sha256(algo.Salt2),
            aPubBytes,
            bPubBytes,
            kKey));

        return new InputCheckPasswordSRP
        {
            SrpId = accountPassword.SrpId.Value,
            A = aPubBytes,
            M1 = m1,
        };
    }

    private static byte[] Sh(byte[] data, byte[] salt) => Sha256(Concat(salt, data, salt));

    private static byte[] Sha256(byte[] data) => SHA256.HashData(data);

    private static byte[] BigIntegerToBigEndian(BigInteger value)
        => value.ToByteArray(isUnsigned: true, isBigEndian: true);

    private static byte[] Pad256(byte[] data)
    {
        if (data.Length == 256)
            return data;
        if (data.Length > 256)
            return data[^256..];
        var padded = new byte[256];
        Buffer.BlockCopy(data, 0, padded, 256 - data.Length, data.Length);
        return padded;
    }

    private static byte[] Concat(params byte[][] arrays)
    {
        var total = 0;
        foreach (var arr in arrays)
            total += arr.Length;
        var result = new byte[total];
        var offset = 0;
        foreach (var arr in arrays)
        {
            Buffer.BlockCopy(arr, 0, result, offset, arr.Length);
            offset += arr.Length;
        }
        return result;
    }
}
