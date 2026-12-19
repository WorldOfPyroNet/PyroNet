using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeWithLayerAsync(int layer, ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeWithLayerFunc
        {
            Layer = layer,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
