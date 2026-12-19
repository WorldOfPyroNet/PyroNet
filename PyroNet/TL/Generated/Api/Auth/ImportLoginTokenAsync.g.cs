using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthLoginToken> ImportLoginTokenAsync(byte[] token, CancellationToken ct = default)
    {
        var req = new AuthImportLoginTokenFunc
        {
            Token = token,
        };
        return _client.CallAsync(req, ct);
    }
}
