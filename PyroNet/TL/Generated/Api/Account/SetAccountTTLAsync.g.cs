using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SetAccountTTLAsync(IAccountDaysTTL ttl, CancellationToken ct = default)
    {
        var req = new AccountSetAccountTTLFunc
        {
            Ttl = ttl,
        };
        return _client.CallAsync(req, ct);
    }
}
