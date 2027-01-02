namespace PyroNet.Connection.Transports;

public interface ITransport : IAsyncDisposable
{
    ulong DataSent { get; }
    ulong DataReceived { get; }
    
    bool RequiresFramePreamble { get; }
    
    Task ConnectAsync(string host, int port, CancellationToken ct = default);
    Task SendPayloadAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default);
    Task<byte[]> ReceivePayloadAsync(int length, CancellationToken ct = default);
}