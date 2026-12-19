using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PyroNetApi
{
    public Task<ITLObject> InvokeWithReCaptchaAsync(string token, ITLObject query, CancellationToken ct = default)
    {
        var req = new InvokeWithReCaptchaFunc
        {
            Token = token,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
