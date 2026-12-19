using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IGlobalPrivacySettings> GetGlobalPrivacySettingsAsync(CancellationToken ct = default)
    {
        var req = new AccountGetGlobalPrivacySettingsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
