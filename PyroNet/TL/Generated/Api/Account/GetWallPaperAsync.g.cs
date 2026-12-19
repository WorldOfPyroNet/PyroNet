using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IWallPaper> GetWallPaperAsync(IInputWallPaper wallpaper, CancellationToken ct = default)
    {
        var req = new AccountGetWallPaperFunc
        {
            Wallpaper = wallpaper,
        };
        return _client.CallAsync(req, ct);
    }
}
