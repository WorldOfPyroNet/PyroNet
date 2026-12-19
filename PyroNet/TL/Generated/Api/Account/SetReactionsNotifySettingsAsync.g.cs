using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IReactionsNotifySettings> SetReactionsNotifySettingsAsync(IReactionsNotifySettings settings, CancellationToken ct = default)
    {
        var req = new AccountSetReactionsNotifySettingsFunc
        {
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
