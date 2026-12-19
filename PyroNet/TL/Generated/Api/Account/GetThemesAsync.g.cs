using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountThemes> GetThemesAsync(string format, long hash, CancellationToken ct = default)
    {
        var req = new AccountGetThemesFunc
        {
            Format = format,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
