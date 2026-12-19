using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthPasswordRecovery> RequestPasswordRecoveryAsync(CancellationToken ct = default)
    {
        var req = new AuthRequestPasswordRecoveryFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
