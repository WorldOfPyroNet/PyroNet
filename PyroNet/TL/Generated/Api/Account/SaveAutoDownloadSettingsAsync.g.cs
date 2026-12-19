using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SaveAutoDownloadSettingsAsync(IAutoDownloadSettings settings, bool low = false, bool high = false, CancellationToken ct = default)
    {
        var req = new AccountSaveAutoDownloadSettingsFunc
        {
            Settings = settings,
            Low = low,
            High = high,
        };
        return _client.CallAsync(req, ct);
    }
}
