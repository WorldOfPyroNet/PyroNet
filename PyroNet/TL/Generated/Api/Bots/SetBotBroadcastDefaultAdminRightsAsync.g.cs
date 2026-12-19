using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> SetBotBroadcastDefaultAdminRightsAsync(IChatAdminRights adminRights, CancellationToken ct = default)
    {
        var req = new BotsSetBotBroadcastDefaultAdminRightsFunc
        {
            AdminRights = adminRights,
        };
        return _client.CallAsync(req, ct);
    }
}
