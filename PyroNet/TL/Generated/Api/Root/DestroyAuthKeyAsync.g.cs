using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<IDestroyAuthKeyRes> DestroyAuthKeyAsync(CancellationToken ct = default)
    {
        var req = new DestroyAuthKeyFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
