using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> EditChannelNewsAsync(IInputChannel channel, bool news, CancellationToken ct = default)
    {
        var req = new ChannelsEditChannelNewsFunc
        {
            Channel = channel,
            News = news,
        };
        return _client.CallAsync(req, ct);
    }
}
