using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> CancelPasswordEmailAsync(CancellationToken ct = default)
    {
        var req = new AccountCancelPasswordEmailFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
