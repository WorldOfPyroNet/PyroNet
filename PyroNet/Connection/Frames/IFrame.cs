namespace PyroNet.Connection.Frames;

public interface IFrame : IAsyncDisposable
{
    ulong DataSent { get; }
    ulong DataReceived { get; }
    
    Task ConnectAsync(string host, int port, CancellationToken ct = default);
    Task SendPacketAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default);
    Task<byte[]> ReceivePacketAsync(CancellationToken ct = default);
}