using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> ToggleWebBrowserSettingsExceptionAsync(string url, bool delete = false, bool? openExternalBrowser = null, CancellationToken ct = default)
    {
        var req = new AccountToggleWebBrowserSettingsExceptionFunc
        {
            Url = url,
            Delete = delete,
            OpenExternalBrowser = openExternalBrowser,
        };
        return _client.CallAsync(req, ct);
    }
}
