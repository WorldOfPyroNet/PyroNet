using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountWebBrowserSettings> UpdateWebBrowserSettingsAsync(bool openExternalBrowser = false, bool displayCloseButton = false, CancellationToken ct = default)
    {
        var req = new AccountUpdateWebBrowserSettingsFunc
        {
            OpenExternalBrowser = openExternalBrowser,
            DisplayCloseButton = displayCloseButton,
        };
        return _client.CallAsync(req, ct);
    }
}
