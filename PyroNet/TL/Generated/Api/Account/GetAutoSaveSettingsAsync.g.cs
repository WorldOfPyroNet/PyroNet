using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountAutoSaveSettings> GetAutoSaveSettingsAsync(CancellationToken ct = default)
    {
        var req = new AccountGetAutoSaveSettingsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
