using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SetAuthorizationTTLAsync(int authorizationTtlDays, CancellationToken ct = default)
    {
        var req = new AccountSetAuthorizationTTLFunc
        {
            AuthorizationTtlDays = authorizationTtlDays,
        };
        return _client.CallAsync(req, ct);
    }
}
