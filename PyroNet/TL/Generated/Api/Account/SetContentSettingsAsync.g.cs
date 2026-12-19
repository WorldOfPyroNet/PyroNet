using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SetContentSettingsAsync(bool sensitiveEnabled = false, CancellationToken ct = default)
    {
        var req = new AccountSetContentSettingsFunc
        {
            SensitiveEnabled = sensitiveEnabled,
        };
        return _client.CallAsync(req, ct);
    }
}
