using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeWithBusinessConnectionAsync(string connectionId, ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeWithBusinessConnectionFunc
        {
            ConnectionId = connectionId,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
