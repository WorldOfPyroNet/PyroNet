using System.Net.Sockets;

namespace PyroNet.Connection.Transports;

/// <summary>
/// MTProto TCP Abridged transport (0xef header byte).
/// </summary>
public sealed class TcpAbridgedTransport : IAsyncDisposable
{
    private readonly TcpClient _tcp = new();
    private NetworkStream? _stream;

    public async Task ConnectAsync(string host, int port, CancellationToken ct = default)
    {
        await _tcp.ConnectAsync(host, port, ct);
        _stream = _tcp.GetStream();
        await _stream.WriteAsync(new byte[] { 0xef }, ct);
        await _stream.FlushAsync(ct);
    }

    public async Task SendPacketAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default)
    {
        if (_stream is null) throw new InvalidOperationException("Transport is not connected.");
        if (payload.Length % 4 != 0) throw new ArgumentException("MTProto payload must be 4-byte aligned.");

        var words = payload.Length / 4;
        if (words < 127)
        {
            await _stream.WriteAsync(new byte[] { (byte)words }, ct);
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
            await _stream.WriteAsync(header, ct);
        }

        await _stream.WriteAsync(payload, ct);
        await _stream.FlushAsync(ct);
    }

    public async Task<byte[]> ReceivePacketAsync(CancellationToken ct = default)
    {
        if (_stream is null) throw new InvalidOperationException("Transport is not connected.");

        var lenByte = new byte[1];
        await _stream.ReadExactlyAsync(lenByte, ct);
        int words;
        if (lenByte[0] < 127)
        {
            words = lenByte[0];
        }
        else
        {
            var ext = new byte[3];
            await _stream.ReadExactlyAsync(ext, ct);
            words = ext[0] | (ext[1] << 8) | (ext[2] << 16);
        }

        var payload = new byte[words * 4];
        await _stream.ReadExactlyAsync(payload, ct);
        return payload;
    }

    public ValueTask DisposeAsync()
    {
        _stream?.Dispose();
        _tcp.Dispose();
        return ValueTask.CompletedTask;
    }
}
