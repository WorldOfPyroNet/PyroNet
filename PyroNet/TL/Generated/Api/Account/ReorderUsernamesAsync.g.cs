using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ReorderUsernamesAsync(List<string> order, CancellationToken ct = default)
    {
        var req = new AccountReorderUsernamesFunc
        {
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
