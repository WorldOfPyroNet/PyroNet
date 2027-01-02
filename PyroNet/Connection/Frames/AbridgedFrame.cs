using PyroNet.Connection.Transports;

namespace PyroNet.Connection.Frames;

public sealed class AbridgedFrame(ITransport transport) : IFrame
{
    public ulong DataSent => transport.DataSent;
    public ulong DataReceived => transport.DataReceived;

    public async Task ConnectAsync(string host, int port, CancellationToken ct = default)
    {
        await transport.ConnectAsync(host, port, ct);
        await transport.SendPayloadAsync(new byte[] { 0xef }, ct);
    }

    public async Task SendPacketAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default)
    {
        if (payload.Length % 4 != 0) throw new ArgumentException("MTProto payload must be 4-byte aligned.");
        if (payload.Length < 8) throw new ArgumentException("MTProto payload must be at least 8 bytes.", nameof(payload));

        var words = payload.Length / 4;
        if (words < 0x7F)
        {
            await transport.SendPayloadAsync(new[] { (byte)words }, ct);
        }
        else
        {
            var header = new byte[]
            {
                0x7f,
                (byte)(words & 0xFF),
                (byte)((words >> 8) & 0xFF),
                (byte)((words >> 16) & 0xFF),
            };
            await transport.SendPayloadAsync(header, ct);
        }
        
        await transport.SendPayloadAsync(payload, ct);
    }

    public async Task<byte[]> ReceivePacketAsync(CancellationToken ct = default)
    {
        var lenByte = await transport.ReceivePayloadAsync(1, ct);
        
        int words;
        if (lenByte[0] < 127)
        {
            words = lenByte[0];
        }
        else
        {
            var ext = await transport.ReceivePayloadAsync(3, ct);
            words = ext[0] | (ext[1] << 8) | (ext[2] << 16);
        }

        return await transport.ReceivePayloadAsync(words * 4, ct);
    }

    public ValueTask DisposeAsync()
    {
        return transport.DisposeAsync();
    }
}