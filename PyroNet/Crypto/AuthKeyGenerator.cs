using System.Buffers.Binary;
using System.Numerics;
using System.Security.Cryptography;
using PyroNet.Connection.Transports;
using PyroNet.TL;

namespace PyroNet.Crypto;

public sealed record AuthKeyResult(byte[] AuthKey, long AuthKeyId, long ServerSalt, long TimeOffset);

/// <summary>
/// Full MTProto 2.0 Diffie-Hellman (DH) key exchange from scratch:
/// req_pq_multi -> resPQ -> req_DH_params -> server_DH_params -> set_client_DH_params -> dh_gen_ok.
/// </summary>
public static class AuthKeyGenerator
{
    private static readonly string[] DefaultTelegramRsaPems =
    [
        // Production DC public key (0xc3b42b026ce86b21)
        "-----BEGIN RSA PUBLIC KEY-----\n" +
        "MIIBCgKCAQEAwVACPi9w23mF3tBkdZz+zwrzKOaaQdr01vAbU4E1pvkfj4sqDsm6\n" +
        "lyDONS789sVoD/xCS9Y0hkkC3gtL1tSfTlgCMOOul9lcixlEKzwKENj1Yz/s7daS\n" +
        "an9tqw3bfUV/nqgbhGX81v/+7RFAEd+RwFnK7a+XYl9sluzHRyVVaTTveB2GazTw\n" +
        "Efzk2DWgkBluml8OREmvfraX3bkHZJTKX4EQSjBbbdJ2ZXIsRrYOXfaA+xayEGB+\n" +
        "8hdlLmAjbCVfaigxX0CDqWeR1yFL9kwd9P0NsZRPsmoqVwMbMu7mStFai6aIhc3n\n" +
        "Slv8kg9qv1m6XHVQY3PnEw+QQtqSIXklHwIDAQAB\n" +
        "-----END RSA PUBLIC KEY-----",
        // Test DC public key
        "-----BEGIN RSA PUBLIC KEY-----\n" +
        "MIIBCgKCAQEAyMEdY1aR+sCR3ZSJrtztKTKqigvO/vBfqACJLZtS7QMgCGXJ6XIR\n" +
        "yy7mx66W0/sOFa7/1mAZtEoIokDP3ShoqF4fVNb6XeqgQfaUHd8wJpDWHcR2OFwv\n" +
        "plUUI1PLTktZ9uW2WE23b+ixNwJjJGwBDJPQEQFBE+vfmH0JP503wr5INS1poWg/\n" +
        "j25sIWeYPHYeOrFp/eXaqhISP6G+q2IeTaWTXpwZj4LzXq5YOpk4bYEQ6mvRq7D1\n" +
        "aHWfYmlEGepfaYR8Q0YqvvhYtMte3ITnuSJs171+GDqpdKcSwHnd6FudwGO4pcCO\n" +
        "j4WcDuXc2CTHgH8gFTNhp/Y8/SpDOhvn9QIDAQAB\n" +
        "-----END RSA PUBLIC KEY-----",
    ];

    private static readonly Lazy<Dictionary<long, (BigInteger Modulus, BigInteger Exponent)>> BuiltInKeys = new(() =>
    {
        var dict = new Dictionary<long, (BigInteger, BigInteger)>();
        foreach (var pem in DefaultTelegramRsaPems)
        {
            var (fp, mod, exp) = ParsePem(pem);
            dict[fp] = (mod, exp);
        }
        return dict;
    });

    public static (long Fingerprint, BigInteger Modulus, BigInteger Exponent) ParsePem(string pem)
    {
        using var rsa = RSA.Create();
        rsa.ImportFromPem(pem);
        var p = rsa.ExportParameters(false);

        var w = new TLWriter();
        w.WriteBytes(p.Modulus!);
        w.WriteBytes(p.Exponent!);
        var sha1 = SHA1.HashData(w.ToArray());
        var fp = BinaryPrimitives.ReadInt64LittleEndian(sha1.AsSpan(12, 8));

        return (
            fp,
            new BigInteger(p.Modulus!, isUnsigned: true, isBigEndian: true),
            new BigInteger(p.Exponent!, isUnsigned: true, isBigEndian: true));
    }

    public static async Task<AuthKeyResult> GenerateAsync(
        TcpAbridgedTransport transport,
        Dictionary<long, (BigInteger Modulus, BigInteger Exponent)>? customRsaKeys = null,
        CancellationToken ct = default)
    {
        var keys = customRsaKeys ?? BuiltInKeys.Value;
        var nonce = new byte[16];
        RandomNumberGenerator.Fill(nonce);

        // 1. req_pq_multi#be7e8ef1
        var reqPq = new TLWriter();
        reqPq.WriteUInt32(0xbe7e8ef1u);
        reqPq.WriteRaw(nonce);
        await SendUnencryptedAsync(transport, reqPq.ToArray(), ct);

        var resPqBytes = await ReceiveUnencryptedAsync(transport, ct);
        var r = new TLReader(resPqBytes);
        var resPqCtor = r.ReadUInt32();
        if (resPqCtor != 0x05162463u) // resPQ
            throw new InvalidDataException($"Expected resPQ (0x05162463), got 0x{resPqCtor:x8}");

        var resNonce = r.ReadRaw(16);
        if (!resNonce.AsSpan().SequenceEqual(nonce))
            throw new InvalidDataException("resPQ nonce mismatch.");

        var serverNonce = r.ReadRaw(16);
        var pqBytes = r.ReadBytes();
        var pq = new BigInteger(pqBytes, isUnsigned: true, isBigEndian: true);

        // Vector<long> server_public_key_fingerprints
        var vecCtor = r.ReadUInt32();
        if (vecCtor != 0x1cb5c415u) throw new InvalidDataException("Expected TL Vector.");
        var fpCount = r.ReadInt32();
        var fingerprints = new long[fpCount];
        for (var i = 0; i < fpCount; i++) fingerprints[i] = r.ReadInt64();

        // 2. Factor PQ = p * q (p < q)
        var (p, q) = FactorizePQ(pq);
        var newNonce = new byte[32];
        RandomNumberGenerator.Fill(newNonce);

        // p_q_inner_data_dc#a9f55f95 (or p_q_inner_data#83c95aec)
        var inner = new TLWriter();
        inner.WriteUInt32(0x83c95aecu);
        inner.WriteBytes(pqBytes);
        inner.WriteBytes(p.ToByteArray(isUnsigned: true, isBigEndian: true));
        inner.WriteBytes(q.ToByteArray(isUnsigned: true, isBigEndian: true));
        inner.WriteRaw(nonce);
        inner.WriteRaw(serverNonce);
        inner.WriteRaw(newNonce);
        var innerBytes = inner.ToArray();

        // SHA1(inner) + inner + random padding -> 255 bytes -> RSA encrypt
        var sha1 = SHA1.HashData(innerBytes);
        var dataWithHash = new byte[255];
        sha1.CopyTo(dataWithHash, 0);
        innerBytes.CopyTo(dataWithHash, 20);
        RandomNumberGenerator.Fill(dataWithHash.AsSpan(20 + innerBytes.Length));

        var selectedFp = fingerprints.FirstOrDefault(fp => keys.ContainsKey(fp));
        if (selectedFp == 0) selectedFp = fingerprints[0];

        if (!keys.TryGetValue(selectedFp, out var rsaKey))
            throw new InvalidOperationException($"No RSA public key found for fingerprint 0x{selectedFp:x16}.");

        var m = new BigInteger(dataWithHash, isUnsigned: true, isBigEndian: true);
        var c = BigInteger.ModPow(m, rsaKey.Exponent, rsaKey.Modulus);
        var encryptedData = ToFixedBigEndian(c, 256);

        // 3. req_DH_params#d712e4be
        var reqDh = new TLWriter();
        reqDh.WriteUInt32(0xd712e4beu);
        reqDh.WriteRaw(nonce);
        reqDh.WriteRaw(serverNonce);
        reqDh.WriteBytes(p.ToByteArray(isUnsigned: true, isBigEndian: true));
        reqDh.WriteBytes(q.ToByteArray(isUnsigned: true, isBigEndian: true));
        reqDh.WriteInt64(selectedFp);
        reqDh.WriteBytes(encryptedData);
        await SendUnencryptedAsync(transport, reqDh.ToArray(), ct);

        var dhResBytes = await ReceiveUnencryptedAsync(transport, ct);
        var dhReader = new TLReader(dhResBytes);
        var dhCtor = dhReader.ReadUInt32();
        if (dhCtor != 0xd0e8075cu) // server_DH_params_ok
            throw new InvalidDataException($"Expected server_DH_params_ok (0xd0e8075c), got 0x{dhCtor:x8}");

        _ = dhReader.ReadRaw(16); // nonce
        _ = dhReader.ReadRaw(16); // server_nonce
        var encryptedAnswer = dhReader.ReadBytes();

        // Derive tmp_aes_key and tmp_aes_iv from new_nonce and server_nonce
        var (tmpKey, tmpIv) = DeriveTmpAesKeyIv(newNonce, serverNonce);
        var answerWithHash = MtProtoCrypto.AesIgeDecrypt(encryptedAnswer, tmpKey, tmpIv);

        // Skip 20-byte SHA1 prefix
        var innerDhReader = new TLReader(answerWithHash[20..]);
        var innerDhCtor = innerDhReader.ReadUInt32();
        if (innerDhCtor != 0xb5890dbau) // server_DH_inner_data
            throw new InvalidDataException($"Expected server_DH_inner_data, got 0x{innerDhCtor:x8}");

        _ = innerDhReader.ReadRaw(16); // nonce
        _ = innerDhReader.ReadRaw(16); // server_nonce
        var g = innerDhReader.ReadInt32();
        var dhPrimeBytes = innerDhReader.ReadBytes();
        var gABytes = innerDhReader.ReadBytes();
        var serverTime = innerDhReader.ReadInt32();

        var dhPrime = new BigInteger(dhPrimeBytes, isUnsigned: true, isBigEndian: true);
        var gA = new BigInteger(gABytes, isUnsigned: true, isBigEndian: true);

        // 4. Generate b (2048-bit), compute g_b = g^b mod dh_prime, auth_key = g_a^b mod dh_prime
        var bBytes = new byte[256];
        RandomNumberGenerator.Fill(bBytes);
        var b = new BigInteger(bBytes, isUnsigned: true, isBigEndian: true);
        var gB = BigInteger.ModPow(new BigInteger(g), b, dhPrime);
        var authKeyBig = BigInteger.ModPow(gA, b, dhPrime);
        var authKey = ToFixedBigEndian(authKeyBig, 256);

        // client_DH_inner_data#6643b654
        var clientDhInner = new TLWriter();
        clientDhInner.WriteUInt32(0x6643b654u);
        clientDhInner.WriteRaw(nonce);
        clientDhInner.WriteRaw(serverNonce);
        clientDhInner.WriteInt64(0); // retry_id
        clientDhInner.WriteBytes(ToFixedBigEndian(gB, 256));
        var clientDhInnerBytes = clientDhInner.ToArray();

        var clientDhHash = SHA1.HashData(clientDhInnerBytes);
        var padLen = (16 - ((20 + clientDhInnerBytes.Length) % 16)) % 16;
        var clientDhPlain = new byte[20 + clientDhInnerBytes.Length + padLen];
        clientDhHash.CopyTo(clientDhPlain, 0);
        clientDhInnerBytes.CopyTo(clientDhPlain, 20);
        RandomNumberGenerator.Fill(clientDhPlain.AsSpan(20 + clientDhInnerBytes.Length));

        var encryptedClientDh = MtProtoCrypto.AesIgeEncrypt(clientDhPlain, tmpKey, tmpIv);

        // 5. set_client_DH_params#f5045f1f
        var setClientDh = new TLWriter();
        setClientDh.WriteUInt32(0xf5045f1fu);
        setClientDh.WriteRaw(nonce);
        setClientDh.WriteRaw(serverNonce);
        setClientDh.WriteBytes(encryptedClientDh);
        await SendUnencryptedAsync(transport, setClientDh.ToArray(), ct);

        var genRes = await ReceiveUnencryptedAsync(transport, ct);
        var genReader = new TLReader(genRes);
        var genCtor = genReader.ReadUInt32();
        if (genCtor != 0x3bcbf734u) // dh_gen_ok
            throw new InvalidDataException($"DH exchange failed with constructor 0x{genCtor:x8}");

        var authKeySha1 = SHA1.HashData(authKey);
        var authKeyId = BinaryPrimitives.ReadInt64LittleEndian(authKeySha1.AsSpan(12, 8));
        var salt = BinaryPrimitives.ReadInt64LittleEndian(newNonce.AsSpan(0, 8))
                   ^ BinaryPrimitives.ReadInt64LittleEndian(serverNonce.AsSpan(0, 8));
        var timeOffset = serverTime - DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        return new AuthKeyResult(authKey, authKeyId, salt, timeOffset);
    }

    private static (byte[] Key, byte[] Iv) DeriveTmpAesKeyIv(byte[] newNonce, byte[] serverNonce)
    {
        var ns = newNonce.Concat(serverNonce).ToArray();
        var sn = serverNonce.Concat(newNonce).ToArray();
        var nn = newNonce.Concat(newNonce).ToArray();

        var sha1Ns = SHA1.HashData(ns);
        var sha1Sn = SHA1.HashData(sn);
        var sha1Nn = SHA1.HashData(nn);

        var key = new byte[32];
        sha1Ns.CopyTo(key, 0);
        sha1Sn.AsSpan(0, 12).CopyTo(key.AsSpan(20));

        var iv = new byte[32];
        sha1Sn.AsSpan(12, 8).CopyTo(iv.AsSpan(0));
        sha1Nn.CopyTo(iv.AsSpan(8));
        newNonce.AsSpan(0, 4).CopyTo(iv.AsSpan(28));
        return (key, iv);
    }

    internal static (BigInteger P, BigInteger Q) FactorizePQ(BigInteger n)
    {
        if (n <= 1)
            throw new ArgumentOutOfRangeException(nameof(n), "PQ must be greater than 1.");
        if (n.IsEven)
            return (2, n / 2);

        if (n <= ulong.MaxValue)
        {
            var (p64, q64) = FactorizePQ64((ulong)n);
            return (p64, q64);
        }

        const int maxAttempts = 64;
        const int maxIterations = 1_000_000;
        var rng = Random.Shared;
        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var x = new BigInteger(rng.Next(2, 1_000_000));
            var y = x;
            var c = new BigInteger(rng.Next(1, 100));
            var d = BigInteger.One;
            for (var iter = 0; iter < maxIterations && d == BigInteger.One; iter++)
            {
                x = (x * x + c) % n;
                y = (y * y + c) % n;
                y = (y * y + c) % n;
                d = BigInteger.GreatestCommonDivisor(BigInteger.Abs(x - y), n);
            }
            if (d > BigInteger.One && d < n)
            {
                var other = n / d;
                return d < other ? (d, other) : (other, d);
            }
        }

        throw new InvalidOperationException("Failed to factorize PQ within iteration limit.");
    }

    private static (ulong P, ulong Q) FactorizePQ64(ulong n)
    {
        const int maxAttempts = 64;
        const int maxIterations = 1_000_000;
        var rng = Random.Shared;

        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var y = (ulong)rng.NextInt64(1, (long)Math.Min(n - 1, int.MaxValue)) + 1;
            var c = (ulong)rng.Next(1, 100);
            var m = 128;
            ulong g = 1, r = 1, q = 1;
            ulong x = 0, ys = 0;

            var totalIters = 0;
            while (g == 1 && totalIters < maxIterations)
            {
                x = y;
                for (ulong i = 0; i < r; i++)
                    y = (ulong)(((UInt128)y * y + c) % n);

                ulong k = 0;
                while (k < r && g == 1 && totalIters < maxIterations)
                {
                    ys = y;
                    var batch = Math.Min((ulong)m, r - k);
                    for (ulong i = 0; i < batch; i++)
                    {
                        y = (ulong)(((UInt128)y * y + c) % n);
                        var diff = x > y ? x - y : y - x;
                        q = (ulong)(((UInt128)q * diff) % n);
                    }
                    g = Gcd64(q, n);
                    k += (ulong)m;
                    totalIters += (int)batch;
                }
                r <<= 1;
            }

            if (g == n)
            {
                do
                {
                    ys = (ulong)(((UInt128)ys * ys + c) % n);
                    var diff = x > ys ? x - ys : ys - x;
                    g = Gcd64(diff, n);
                } while (g == 1);
            }

            if (g > 1 && g < n)
            {
                var other = n / g;
                return g < other ? (g, other) : (other, g);
            }
        }

        throw new InvalidOperationException("Failed to factorize 64-bit PQ within iteration limit.");
    }

    private static ulong Gcd64(ulong a, ulong b)
    {
        while (b != 0)
        {
            var t = a % b;
            a = b;
            b = t;
        }
        return a;
    }

    private static byte[] ToFixedBigEndian(BigInteger value, int length)
    {
        var raw = value.ToByteArray(isUnsigned: true, isBigEndian: true);
        if (raw.Length == length) return raw;
        if (raw.Length > length) return raw[^length..];
        var padded = new byte[length];
        raw.CopyTo(padded, length - raw.Length);
        return padded;
    }

    private static async Task SendUnencryptedAsync(TcpAbridgedTransport transport, byte[] body, CancellationToken ct)
    {
        var w = new TLWriter();
        w.WriteInt64(0); // auth_key_id = 0
        w.WriteInt64(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() << 20);
        w.WriteInt32(body.Length);
        w.WriteRaw(body);
        await transport.SendPacketAsync(w.ToArray(), ct);
    }

    private static async Task<byte[]> ReceiveUnencryptedAsync(TcpAbridgedTransport transport, CancellationToken ct)
    {
        var packet = await transport.ReceivePacketAsync(ct);
        var r = new TLReader(packet);
        _ = r.ReadInt64(); // auth_key_id == 0
        _ = r.ReadInt64(); // message_id
        var len = r.ReadInt32();
        return r.ReadRaw(len);
    }
}
