using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthLoggedOut> LogOutAsync(CancellationToken ct = default)
    {
        var req = new AuthLogOutFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
