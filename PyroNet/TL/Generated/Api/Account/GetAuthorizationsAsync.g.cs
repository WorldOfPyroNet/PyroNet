using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountAuthorizations> GetAuthorizationsAsync(CancellationToken ct = default)
    {
        var req = new AccountGetAuthorizationsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
