using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthAuthorization> ImportWebTokenAuthorizationAsync(int apiId, string apiHash, string webAuthToken, CancellationToken ct = default)
    {
        var req = new AuthImportWebTokenAuthorizationFunc
        {
            ApiId = apiId,
            ApiHash = apiHash,
            WebAuthToken = webAuthToken,
        };
        return _client.CallAsync(req, ct);
    }
}
