using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthAuthorization> RecoverPasswordAsync(string code, IAccountPasswordInputSettings? newSettings = null, CancellationToken ct = default)
    {
        var req = new AuthRecoverPasswordFunc
        {
            Code = code,
            NewSettings = newSettings,
        };
        return _client.CallAsync(req, ct);
    }
}
