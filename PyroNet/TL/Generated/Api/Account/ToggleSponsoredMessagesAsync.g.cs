using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ToggleSponsoredMessagesAsync(bool enabled, CancellationToken ct = default)
    {
        var req = new AccountToggleSponsoredMessagesFunc
        {
            Enabled = enabled,
        };
        return _client.CallAsync(req, ct);
    }
}
