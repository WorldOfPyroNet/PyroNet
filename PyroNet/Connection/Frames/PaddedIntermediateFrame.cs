using System.Buffers.Binary;
using System.Security.Cryptography;
using PyroNet.Connection.Transports;

namespace PyroNet.Connection.Frames;

public sealed class PaddedIntermediateFrame(ITransport transport) : IFrame
{
    public ulong DataSent => transport.DataSent;
    public ulong DataReceived => transport.DataReceived;
    
    public async Task ConnectAsync(string host, int port, CancellationToken ct = default)
    {
        await transport.ConnectAsync(host, port, ct);
        await transport.SendPayloadAsync(new byte[] { 0xdd, 0xdd, 0xdd, 0xdd }, ct);
    }

    public async Task SendPacketAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default)
    {
        if (payload.Length < 8) throw new ArgumentException("MTProto payload must be at least 8 bytes.", nameof(payload));
        
        var plain         = BinaryPrimitives.ReadInt64LittleEndian(payload.Span) is 0L;
        var paddingLength = RandomNumberGenerator.GetInt32(plain ? 257 : 16);
        
        var frame = new byte[4 + payload.Length + paddingLength];
        BinaryPrimitives.WriteInt32LittleEndian(frame, payload.Length + paddingLength);
        payload.Span.CopyTo(frame.AsSpan(4));
        RandomNumberGenerator.Fill(frame.AsSpan(4 + payload.Length));

        await transport.SendPayloadAsync(frame, ct);
    }

    public async Task<byte[]> ReceivePacketAsync(CancellationToken ct = default)
    {
        var totalLength = BinaryPrimitives.ReadInt32LittleEndian(await transport.ReceivePayloadAsync(4, ct));
        if (totalLength < 0) throw new InvalidDataException($"Invalid padded intermediate frame length: {totalLength}");
        return await transport.ReceivePayloadAsync(totalLength, ct);
    }
    
    public ValueTask DisposeAsync()
    {
        return transport.DisposeAsync();
    }
}