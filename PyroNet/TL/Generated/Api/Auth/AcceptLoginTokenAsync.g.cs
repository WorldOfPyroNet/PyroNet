using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthorization> AcceptLoginTokenAsync(byte[] token, CancellationToken ct = default)
    {
        var req = new AuthAcceptLoginTokenFunc
        {
            Token = token,
        };
        return _client.CallAsync(req, ct);
    }
}
