using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountDaysTTL> GetAccountTTLAsync(CancellationToken ct = default)
    {
        var req = new AccountGetAccountTTLFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
