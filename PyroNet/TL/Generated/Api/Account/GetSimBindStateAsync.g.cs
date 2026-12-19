using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> GetSimBindStateAsync(CancellationToken ct = default)
    {
        var req = new AccountGetSimBindStateFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
