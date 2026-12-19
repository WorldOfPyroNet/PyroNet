using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ResetNotifySettingsAsync(CancellationToken ct = default)
    {
        var req = new AccountResetNotifySettingsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
