using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountWebBrowserSettings> DeleteWebBrowserSettingsExceptionsAsync(CancellationToken ct = default)
    {
        var req = new AccountDeleteWebBrowserSettingsExceptionsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
