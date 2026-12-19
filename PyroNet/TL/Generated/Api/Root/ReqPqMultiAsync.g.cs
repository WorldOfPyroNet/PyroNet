using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<IResPQ> ReqPqMultiAsync(byte[] nonce, CancellationToken ct = default)
    {
        var req = new ReqPqMultiFunc
        {
            Nonce = nonce,
        };
        return _client.CallAsync(req, ct);
    }
}
