using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SaveThemeAsync(IInputTheme theme, bool unsave, CancellationToken ct = default)
    {
        var req = new AccountSaveThemeFunc
        {
            Theme = theme,
            Unsave = unsave,
        };
        return _client.CallAsync(req, ct);
    }
}
