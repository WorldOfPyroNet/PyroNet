using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IChannelsSendAsPeers> GetSendAsAsync(IInputPeer peer, bool forPaidReactions = false, bool forLiveStories = false, CancellationToken ct = default)
    {
        var req = new ChannelsGetSendAsFunc
        {
            Peer = peer,
            ForPaidReactions = forPaidReactions,
            ForLiveStories = forLiveStories,
        };
        return _client.CallAsync(req, ct);
    }
}
