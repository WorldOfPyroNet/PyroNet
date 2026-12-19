using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthAuthorization> CheckPasswordAsync(IInputCheckPasswordSRP password, CancellationToken ct = default)
    {
        var req = new AuthCheckPasswordFunc
        {
            Password = password,
        };
        return _client.CallAsync(req, ct);
    }
}
