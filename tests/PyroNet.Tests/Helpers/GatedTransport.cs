using PyroNet.Connection.Transports;

namespace PyroNet.Tests.Helpers;

// Holds every send open until Gate is completed.
internal sealed class GatedTransport : ITransport
{
    public TaskCompletionSource Gate { get; } = new();
    public int Calls { get; private set; }

    public ulong DataSent => 0;
    public ulong DataReceived => 0;
    public bool RequiresFramePreamble => false;

    public Task ConnectAsync(string host, int port, CancellationToken ct = default) => Task.CompletedTask;

    public Task SendPayloadAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default)
    {
        Calls++;
        return Gate.Task;
    }

    public Task<byte[]> ReceivePayloadAsync(int length, CancellationToken ct = default) => throw new NotSupportedException();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}