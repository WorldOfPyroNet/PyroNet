using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesChatInviteJoinResult> JoinChannelAsync(IInputChannel channel, bool forNews = false, CancellationToken ct = default)
    {
        var req = new ChannelsJoinChannelFunc
        {
            Channel = channel,
            ForNews = forNews,
        };
        return _client.CallAsync(req, ct);
    }
}
