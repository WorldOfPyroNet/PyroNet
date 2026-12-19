using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<List<IWallPaper>> GetMultiWallPapersAsync(List<IInputWallPaper> wallpapers, CancellationToken ct = default)
    {
        var req = new AccountGetMultiWallPapersFunc
        {
            Wallpapers = wallpapers,
        };
        return _client.CallAsync(req, ct);
    }
}
