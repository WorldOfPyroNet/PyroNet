using PyroNet.Connection.Transports;

namespace PyroNet.Tests.Helpers;

// Add using directives for your own namespaces.
// Assumes FullFrame, AbridgedFrame, IntermediateFrame and PaddedIntermediateFrame,
// each with an (ITransport) constructor.
internal sealed class MemoryTransport : ITransport
{
    private readonly MemoryStream _sent = new();
    private readonly MemoryStream _incoming = new();

    public byte[] Sent => _sent.ToArray();
    public ulong DataSent => (ulong)_sent.Length;
    public ulong DataReceived => (ulong)_incoming.Position;
    public bool Disposed { get; private set; }
    public bool RequiresFramePreamble { get; init; }

    public void Enqueue(byte[] bytes)
    {
        var position = _incoming.Position;
        _incoming.Seek(0, SeekOrigin.End);
        _incoming.Write(bytes);
        _incoming.Position = position;
    }

    public void ClearSent() => _sent.SetLength(0);

    public Task ConnectAsync(string host, int port, CancellationToken ct = default) => Task.CompletedTask;

    public Task SendPayloadAsync(ReadOnlyMemory<byte> payload, CancellationToken ct = default)
    {
        _sent.Write(payload.Span);
        return Task.CompletedTask;
    }

    public Task<byte[]> ReceivePayloadAsync(int length, CancellationToken ct = default)
    {
        if (length > _incoming.Length - _incoming.Position) throw new EndOfStreamException();

        var buffer = new byte[length];
        _incoming.ReadExactly(buffer);
        return Task.FromResult(buffer);
    }

    public ValueTask DisposeAsync()
    {
        Disposed = true;
        return ValueTask.CompletedTask;
    }
}