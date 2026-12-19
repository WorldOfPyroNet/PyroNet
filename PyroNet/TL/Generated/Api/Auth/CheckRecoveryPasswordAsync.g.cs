using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<bool> CheckRecoveryPasswordAsync(string code, CancellationToken ct = default)
    {
        var req = new AuthCheckRecoveryPasswordFunc
        {
            Code = code,
        };
        return _client.CallAsync(req, ct);
    }
}
