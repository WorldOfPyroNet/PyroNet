using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using PyroNet.Crypto;
using PyroNet.Session;

[assembly: InternalsVisibleTo("PyroNet.Tests")]

namespace PyroNet.Connection.Transports;

public sealed class ObfuscationTransport(ITransport backingTransport, MtProtoSession mtProtoSession) : ITransport
{
    internal Action<byte[]> FillRandom { private get; init; } = bytes => RandomNumberGenerator.Fill(bytes);
    
    private AesCtr? _encryptionCypher;
    private AesCtr? _decryptionCypher;
    
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    
    private static readonly byte[][] InvalidPreambles = [
        [0xef],                   // Abridged
        [0xee, 0xee, 0xee, 0xee], // Intermediate,
        [0xdd, 0xdd, 0xdd, 0xdd], // Padded Intermediate,
        [0x16, 0x03, 0x01, 0x02], // Tls handshake
        [.."POST"u8],
        [.."GET "u8],
        [.."HEAD"u8],
        [.."OPTI"u8],
    ];

    public ulong DataSent => backingTransport.DataSent;
    public ulong DataReceived => backingTransport.DataReceived;

    public bool RequiresFramePreamble => true;
    
    public async Task ConnectAsync(string host, int port, CancellationToken ct = default)
    {
        DisposeCyphers();
        await backingTransport.ConnectAsync(host, port, ct);
    }

    public async Task SendPayloadAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default)
    {
        await _sendLock.WaitAsync(ct);
        
        try
        {
            if (_encryptionCypher is null)
            {
                await InitConnection(payload.ToArray(), ct);
                return;
            }

            var encrypted = payload.ToArray();
            _encryptionCypher.EncryptDecrypt(encrypted);
            await backingTransport.SendPayloadAsync(encrypted, ct);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    public async Task<byte[]> ReceivePayloadAsync(int length, CancellationToken ct = default)
    {
        var cipher     = _decryptionCypher ?? throw new InvalidOperationException("Data received before obfuscation was initialized.");
        var cipherText = await backingTransport.ReceivePayloadAsync(length, ct);
        
        cipher.EncryptDecrypt(cipherText);

        return cipherText;
    }
    
    private async ValueTask InitConnection(byte[] preamble, CancellationToken ct = default)
    {
        if (preamble.Length is 1) preamble = [ preamble[0], preamble[0], preamble[0], preamble[0] ];
        if (preamble.Length is not 4) throw new NotImplementedException("Framing preambles must be 0, 1, or 4 bytes.");
        
        var dc = mtProtoSession.DcId;
        if (mtProtoSession.IsTestServer) dc += 10_000;
        if (mtProtoSession.IsMediaOnly)  dc = (ushort)(ushort.MaxValue - dc + 1);

        var ivPrimary = new byte[64];

        while (true)
        {
            FillRandom(ivPrimary);

            if (InvalidPreambles.Any(p => p.SequenceEqual(ivPrimary.Take(p.Length)))) continue;
            if (BinaryPrimitives.ReadInt32LittleEndian(ivPrimary.AsSpan(4, 4)) is 0) continue;

            break;
        }
        
        preamble.CopyTo(ivPrimary.AsSpan(56));
        BinaryPrimitives.WriteUInt16LittleEndian(ivPrimary.AsSpan(60), dc);
        
        var ivSecondary = ivPrimary.Reverse().ToArray();

        var (encryptionKey, encryptionIv) = (  ivPrimary[8..40],   ivPrimary[40..56]);
        var (decryptionKey, decryptionIv) = (ivSecondary[8..40], ivSecondary[40..56]);
        
        _encryptionCypher = new AesCtr(encryptionKey, encryptionIv);
        _decryptionCypher = new AesCtr(decryptionKey, decryptionIv);

        var encrypted = (byte[])ivPrimary.Clone();
        
        _encryptionCypher.EncryptDecrypt(encrypted);
        
        encrypted.AsSpan(56).CopyTo(ivPrimary.AsSpan(56));
        
        await backingTransport.SendPayloadAsync(ivPrimary, ct);
    }
    
    private void DisposeCyphers()
    {
        _encryptionCypher?.Dispose();
        _decryptionCypher?.Dispose();
        
        _encryptionCypher = null;
        _decryptionCypher = null;
    }
    
    public ValueTask DisposeAsync()
    {
        DisposeCyphers();
        _sendLock.Dispose();
        return backingTransport.DisposeAsync();
    }
}