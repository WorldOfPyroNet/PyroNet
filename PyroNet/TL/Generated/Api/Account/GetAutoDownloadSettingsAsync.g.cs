using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountAutoDownloadSettings> GetAutoDownloadSettingsAsync(CancellationToken ct = default)
    {
        var req = new AccountGetAutoDownloadSettingsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
