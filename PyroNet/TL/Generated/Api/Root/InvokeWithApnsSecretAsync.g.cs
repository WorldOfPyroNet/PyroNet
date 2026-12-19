using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeWithApnsSecretAsync(string nonce, string secret, ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeWithApnsSecretFunc
        {
            Nonce = nonce,
            Secret = secret,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
