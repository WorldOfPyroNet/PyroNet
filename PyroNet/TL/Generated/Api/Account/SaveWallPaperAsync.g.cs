using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SaveWallPaperAsync(IInputWallPaper wallpaper, bool unsave, IWallPaperSettings settings, CancellationToken ct = default)
    {
        var req = new AccountSaveWallPaperFunc
        {
            Wallpaper = wallpaper,
            Unsave = unsave,
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
