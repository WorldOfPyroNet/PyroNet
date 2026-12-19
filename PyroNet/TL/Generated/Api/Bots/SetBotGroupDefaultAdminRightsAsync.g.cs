using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> SetBotGroupDefaultAdminRightsAsync(IChatAdminRights adminRights, CancellationToken ct = default)
    {
        var req = new BotsSetBotGroupDefaultAdminRightsFunc
        {
            AdminRights = adminRights,
        };
        return _client.CallAsync(req, ct);
    }
}
