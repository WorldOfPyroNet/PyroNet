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
        var plain = BinaryPrimitives.ReadInt64LittleEndian(payload.Span) is 0L;
        
        var paddingLength = plain
            ? RandomNumberGenerator.GetInt32(int.MaxValue) % 257
            : RandomNumberGenerator.GetInt32(int.MaxValue) % 16;
        
        var totalLength = new byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(totalLength, payload.Length + paddingLength);
        
        byte[] newPayload = [
            ..totalLength,
            ..payload.ToArray(),
            ..RandomNumberGenerator.GetBytes(paddingLength)
        ];
        
        await transport.SendPayloadAsync(newPayload, ct);
    }

    public async Task<byte[]> ReceivePacketAsync(CancellationToken ct = default)
    {
        var totalLength = BinaryPrimitives.ReadInt32LittleEndian(await transport.ReceivePayloadAsync(4, ct));
        return await transport.ReceivePayloadAsync(totalLength, ct);
    }
    
    public ValueTask DisposeAsync()
    {
        return transport.DisposeAsync();
    }
}