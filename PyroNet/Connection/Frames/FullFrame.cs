using System.Buffers.Binary;
using PyroNet.Connection.Transports;
using PyroNet.Crypto;

namespace PyroNet.Connection.Frames;

public sealed class FullFrame : IFrame
{
    private readonly ITransport _transport;
    
    private int _sendSequenceNumber    = -1;
    private int _receiveSequenceNumber = -1;

    public ulong DataSent => _transport.DataSent;
    public ulong DataReceived => _transport.DataReceived;
    
    public FullFrame(ITransport transport)
    {
        if (transport.RequiresFramePreamble)
        {
            throw new ArgumentException($"Provided transport '{transport.GetType()}' is not compatible with full framing as it requires a frame preamble.", nameof(transport));
        }
        
        _transport = transport;
    }
    
    public async Task ConnectAsync(string host, int port, CancellationToken ct = default)
    {
        _sendSequenceNumber = _receiveSequenceNumber = -1;
        await _transport.ConnectAsync(host, port, ct);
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
        
        await _transport.SendPayloadAsync(buffer, ct);
    }

    public async Task<byte[]> ReceivePacketAsync(CancellationToken ct = default)
    {
        var lengthBytes    = await _transport.ReceivePayloadAsync(4, ct);
        var length         = BinaryPrimitives.ReadInt32LittleEndian(lengthBytes);
        
        if (length < 16) throw new InvalidDataException($"Invalid full frame length: {length}");
        
        var sequenceBytes  = await _transport.ReceivePayloadAsync(4, ct);
        var sequenceNumber = BinaryPrimitives.ReadInt32LittleEndian(sequenceBytes);
        var buffer         = await _transport.ReceivePayloadAsync(length - 12, ct);
        var crcRead        = BinaryPrimitives.ReadUInt32LittleEndian(await _transport.ReceivePayloadAsync(4, ct));
        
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
        return _transport.DisposeAsync();
    }
}