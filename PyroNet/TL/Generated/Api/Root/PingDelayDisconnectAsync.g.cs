using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<IPong> PingDelayDisconnectAsync(long pingId, int disconnectDelay, CancellationToken ct = default)
    {
        var req = new PingDelayDisconnectFunc
        {
            PingId = pingId,
            DisconnectDelay = disconnectDelay,
        };
        return _client.CallAsync(req, ct);
    }
}
