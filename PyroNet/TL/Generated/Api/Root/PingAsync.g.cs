using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<IPong> PingAsync(long pingId, CancellationToken ct = default)
    {
        var req = new PingFunc
        {
            PingId = pingId,
        };
        return _client.CallAsync(req, ct);
    }
}
