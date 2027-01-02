using System.Buffers.Binary;
using PyroNet.Connection.Transports;
using PyroNet.Crypto;

namespace PyroNet.Connection.Frames;

public sealed class FullFrame(ITransport transport) : IFrame
{
    private int _sendSequenceNumber    = -1;
    private int _receiveSequenceNumber = -1;
    
    public ulong DataSent => transport.DataSent;
    public ulong DataReceived => transport.DataReceived;
    
    public async Task ConnectAsync(string host, int port, CancellationToken ct = default)
    {
        _sendSequenceNumber = _receiveSequenceNumber = -1;
        await transport.ConnectAsync(host, port, ct);
    }

    public async Task SendPacketAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default)
    {
        if (payload.Length < 8) throw new ArgumentException("MTProto payload must be at least 8 bytes.", nameof(payload));
        
        var length = payload.Length + 12;
        var sequenceNumber = Interlocked.Increment(ref _sendSequenceNumber);

        var buffer = new byte[length];
        
        BinaryPrimitives.WriteInt32LittleEndian(buffer.AsSpan(0), length);
        BinaryPrimitives.WriteInt32LittleEndian(buffer.AsSpan(4), sequenceNumber);
        
        payload.CopyTo(buffer.AsMemory(8));
        
        var crc32 = Crc32.Compute(buffer.AsSpan(0, 4 + 4 + payload.Length));
        
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(4 + 4 + payload.Length), crc32);
        
        await transport.SendPayloadAsync(buffer, ct);
    }

    public async Task<byte[]> ReceivePacketAsync(CancellationToken ct = default)
    {
        var lengthBytes    = await transport.ReceivePayloadAsync(4, ct);
        var length         = BinaryPrimitives.ReadInt32LittleEndian(lengthBytes);
        
        if (length < 16) throw new InvalidDataException($"Invalid full frame length: {length}");
        
        var sequenceBytes  = await transport.ReceivePayloadAsync(4, ct);
        var sequenceNumber = BinaryPrimitives.ReadInt32LittleEndian(sequenceBytes);
        var buffer         = await transport.ReceivePayloadAsync(length - 12, ct);
        var crcRead        = BinaryPrimitives.ReadUInt32LittleEndian(await transport.ReceivePayloadAsync(4, ct));
        
        var state = Crc32.Append(0xffffffffu, lengthBytes);
        state     = Crc32.Append(state, sequenceBytes);
        state     = Crc32.Append(state, buffer);
        
        var crcComputed = ~state;

        if (crcRead != crcComputed) throw new InvalidDataException("Full frame received does not match expected crc32 value");
        if (sequenceNumber != Interlocked.Increment(ref _receiveSequenceNumber)) throw new InvalidDataException("Full frame received does not match expected sequence number");

        return buffer;
    }
    
    public ValueTask DisposeAsync()
    {
        return transport.DisposeAsync();
    }
}