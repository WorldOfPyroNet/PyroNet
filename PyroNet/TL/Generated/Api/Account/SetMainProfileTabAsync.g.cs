using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SetMainProfileTabAsync(IProfileTab tab, CancellationToken ct = default)
    {
        var req = new AccountSetMainProfileTabFunc
        {
            Tab = tab,
        };
        return _client.CallAsync(req, ct);
    }
}
