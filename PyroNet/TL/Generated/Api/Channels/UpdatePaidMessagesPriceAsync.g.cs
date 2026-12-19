using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> UpdatePaidMessagesPriceAsync(IInputChannel channel, long sendPaidMessagesStars, bool broadcastMessagesAllowed = false, CancellationToken ct = default)
    {
        var req = new ChannelsUpdatePaidMessagesPriceFunc
        {
            Channel = channel,
            SendPaidMessagesStars = sendPaidMessagesStars,
            BroadcastMessagesAllowed = broadcastMessagesAllowed,
        };
        return _client.CallAsync(req, ct);
    }
}
