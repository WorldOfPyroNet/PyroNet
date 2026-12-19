using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<IDestroySessionRes> DestroySessionAsync(long sessionId, CancellationToken ct = default)
    {
        var req = new DestroySessionFunc
        {
            SessionId = sessionId,
        };
        return _client.CallAsync(req, ct);
    }
}
