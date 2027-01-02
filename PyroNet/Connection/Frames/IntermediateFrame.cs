using System.Buffers.Binary;
using PyroNet.Connection.Transports;

namespace PyroNet.Connection.Frames;

public sealed class IntermediateFrame(ITransport transport) : IFrame
{
    public ulong DataSent => transport.DataSent;
    public ulong DataReceived => transport.DataReceived;
    
    public async Task ConnectAsync(string host, int port, CancellationToken ct = default)
    {
        await transport.ConnectAsync(host, port, ct);
        await transport.SendPayloadAsync(new byte[] { 0xee, 0xee, 0xee, 0xee }, ct);
    }

    public async Task SendPacketAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default)
    {
        if (payload.Length < 8) throw new ArgumentException("MTProto payload must be at least 8 bytes.", nameof(payload));
        
        var length = new byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(length, payload.Length);
        
        await transport.SendPayloadAsync(length, ct);
        await transport.SendPayloadAsync(payload, ct);
    }

    public async Task<byte[]> ReceivePacketAsync(CancellationToken ct = default)
    {
        var length = BinaryPrimitives.ReadInt32LittleEndian(await transport.ReceivePayloadAsync(4, ct));
        return await transport.ReceivePayloadAsync(length, ct);
    }
    
    public ValueTask DisposeAsync()
    {
        return transport.DisposeAsync();
    }
}