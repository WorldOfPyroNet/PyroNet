using System.Net.Sockets;

namespace PyroNet.Connection.Transports;

/// <summary>
/// MTProto TCP transport.
/// </summary>
public sealed class TcpTransport : ITransport
{
    private TcpClient? _tcp;
    private NetworkStream? _stream;

    private ulong _sentBytes;
    private ulong _receivedBytes;
    
    public ulong DataSent     => _sentBytes;
    public ulong DataReceived => _receivedBytes;

    public bool RequiresFramePreamble => false;

    public async Task ConnectAsync(string host, int port, CancellationToken ct = default)
    {
        await DisposeAsync();
        
        _tcp = new TcpClient();
        
        await _tcp.ConnectAsync(host, port, ct);
        _stream = _tcp.GetStream();
    }

    public async Task SendPayloadAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default)
    {
        if (_stream is null) throw new InvalidOperationException("Transport is not connected.");
        
        await _stream.WriteAsync(payload, ct);
        await _stream.FlushAsync(ct);
        Interlocked.Add(ref _sentBytes, (ulong)payload.Length);
    }

    public async Task<byte[]> ReceivePayloadAsync(int length, CancellationToken ct = default)
    {
        if (_stream is null) throw new InvalidOperationException("Transport is not connected.");
        
        var payload = new byte[length];
        await _stream.ReadExactlyAsync(payload, ct);
        Interlocked.Add(ref _receivedBytes, (ulong)payload.Length);
        return payload;
    }

    public ValueTask DisposeAsync()
    {
        _stream?.Dispose();
        _tcp?.Dispose();
        return ValueTask.CompletedTask;
    }
}
