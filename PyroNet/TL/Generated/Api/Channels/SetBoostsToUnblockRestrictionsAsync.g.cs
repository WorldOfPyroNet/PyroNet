using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> SetBoostsToUnblockRestrictionsAsync(IInputChannel channel, int boosts, CancellationToken ct = default)
    {
        var req = new ChannelsSetBoostsToUnblockRestrictionsFunc
        {
            Channel = channel,
            Boosts = boosts,
        };
        return _client.CallAsync(req, ct);
    }
}
