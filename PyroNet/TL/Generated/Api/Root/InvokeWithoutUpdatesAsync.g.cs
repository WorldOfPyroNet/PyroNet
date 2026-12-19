using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeWithoutUpdatesAsync(ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeWithoutUpdatesFunc
        {
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
