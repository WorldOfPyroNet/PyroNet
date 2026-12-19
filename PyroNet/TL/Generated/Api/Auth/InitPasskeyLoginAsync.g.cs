using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthPasskeyLoginOptions> InitPasskeyLoginAsync(int apiId, string apiHash, CancellationToken ct = default)
    {
        var req = new AuthInitPasskeyLoginFunc
        {
            ApiId = apiId,
            ApiHash = apiHash,
        };
        return _client.CallAsync(req, ct);
    }
}
