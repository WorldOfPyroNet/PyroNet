using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ResetWallPapersAsync(CancellationToken ct = default)
    {
        var req = new AccountResetWallPapersFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
