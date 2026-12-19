using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> InstallThemeAsync(bool dark = false, IInputTheme? theme = null, string? format = null, IBaseTheme? baseTheme = null, CancellationToken ct = default)
    {
        var req = new AccountInstallThemeFunc
        {
            Dark = dark,
            Theme = theme,
            Format = format,
            BaseTheme = baseTheme,
        };
        return _client.CallAsync(req, ct);
    }
}
