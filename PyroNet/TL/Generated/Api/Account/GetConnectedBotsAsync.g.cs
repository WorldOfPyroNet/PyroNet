using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountConnectedBots> GetConnectedBotsAsync(CancellationToken ct = default)
    {
        var req = new AccountGetConnectedBotsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
