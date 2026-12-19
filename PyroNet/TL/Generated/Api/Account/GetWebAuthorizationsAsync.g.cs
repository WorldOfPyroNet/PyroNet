using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountWebAuthorizations> GetWebAuthorizationsAsync(CancellationToken ct = default)
    {
        var req = new AccountGetWebAuthorizationsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
