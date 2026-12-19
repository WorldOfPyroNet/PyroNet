using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> EditAdminAsync(IInputChannel channel, IInputUser userId, IChatAdminRights adminRights, string? rank = null, CancellationToken ct = default)
    {
        var req = new ChannelsEditAdminFunc
        {
            Channel = channel,
            UserId = userId,
            AdminRights = adminRights,
            Rank = rank,
        };
        return _client.CallAsync(req, ct);
    }
}
