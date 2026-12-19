using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesChatFull> GetFullChannelAsync(IInputChannel channel, CancellationToken ct = default)
    {
        var req = new ChannelsGetFullChannelFunc
        {
            Channel = channel,
        };
        return _client.CallAsync(req, ct);
    }
}
