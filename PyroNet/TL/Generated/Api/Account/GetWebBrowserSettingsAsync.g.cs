using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountWebBrowserSettings> GetWebBrowserSettingsAsync(long hash, CancellationToken ct = default)
    {
        var req = new AccountGetWebBrowserSettingsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
