using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeWithGooglePlayIntegrityAsync(string nonce, string token, ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeWithGooglePlayIntegrityFunc
        {
            Nonce = nonce,
            Token = token,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
