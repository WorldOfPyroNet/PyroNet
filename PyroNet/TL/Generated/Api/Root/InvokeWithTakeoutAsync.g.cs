using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeWithTakeoutAsync(long takeoutId, ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeWithTakeoutFunc
        {
            TakeoutId = takeoutId,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
