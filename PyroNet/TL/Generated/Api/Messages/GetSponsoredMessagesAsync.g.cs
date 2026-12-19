using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSponsoredMessages> GetSponsoredMessagesAsync(IInputPeer peer, int? msgId = null, CancellationToken ct = default)
    {
        var req = new MessagesGetSponsoredMessagesFunc
        {
            Peer = peer,
            MsgId = msgId,
        };
        return _client.CallAsync(req, ct);
    }
}
