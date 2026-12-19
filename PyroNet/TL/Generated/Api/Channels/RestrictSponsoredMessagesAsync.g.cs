using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> RestrictSponsoredMessagesAsync(IInputChannel channel, bool restricted, CancellationToken ct = default)
    {
        var req = new ChannelsRestrictSponsoredMessagesFunc
        {
            Channel = channel,
            Restricted = restricted,
        };
        return _client.CallAsync(req, ct);
    }
}
