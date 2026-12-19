using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<bool> CancelWebTokenAuthorizationAsync(string webAuthToken, CancellationToken ct = default)
    {
        var req = new AuthCancelWebTokenAuthorizationFunc
        {
            WebAuthToken = webAuthToken,
        };
        return _client.CallAsync(req, ct);
    }
}
