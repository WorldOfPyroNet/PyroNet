using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> InstallWallPaperAsync(IInputWallPaper wallpaper, IWallPaperSettings settings, CancellationToken ct = default)
    {
        var req = new AccountInstallWallPaperFunc
        {
            Wallpaper = wallpaper,
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
