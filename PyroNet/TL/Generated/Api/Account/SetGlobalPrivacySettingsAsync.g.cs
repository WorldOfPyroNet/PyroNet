using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IGlobalPrivacySettings> SetGlobalPrivacySettingsAsync(IGlobalPrivacySettings settings, CancellationToken ct = default)
    {
        var req = new AccountSetGlobalPrivacySettingsFunc
        {
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
