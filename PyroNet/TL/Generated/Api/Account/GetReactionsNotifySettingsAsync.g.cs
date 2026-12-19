using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IReactionsNotifySettings> GetReactionsNotifySettingsAsync(CancellationToken ct = default)
    {
        var req = new AccountGetReactionsNotifySettingsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
