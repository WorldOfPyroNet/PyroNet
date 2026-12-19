using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesChats> GetChannelRecommendationsAsync(IInputChannel? channel = null, CancellationToken ct = default)
    {
        var req = new ChannelsGetChannelRecommendationsFunc
        {
            Channel = channel,
        };
        return _client.CallAsync(req, ct);
    }
}
