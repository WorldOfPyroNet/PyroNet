using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<bool> ResetAuthorizationsAsync(CancellationToken ct = default)
    {
        var req = new AuthResetAuthorizationsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
