using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ResetAuthorizationAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountResetAuthorizationFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
