using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> GetBotBusinessConnectionAsync(string connectionId, CancellationToken ct = default)
    {
        var req = new AccountGetBotBusinessConnectionFunc
        {
            ConnectionId = connectionId,
        };
        return _client.CallAsync(req, ct);
    }
}
