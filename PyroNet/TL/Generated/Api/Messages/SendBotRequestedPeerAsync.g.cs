using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendBotRequestedPeerAsync(IInputPeer peer, int buttonId, List<IInputPeer> requestedPeers, int? msgId = null, string? webappReqId = null, CancellationToken ct = default)
    {
        var req = new MessagesSendBotRequestedPeerFunc
        {
            Peer = peer,
            ButtonId = buttonId,
            RequestedPeers = requestedPeers,
            MsgId = msgId,
            WebappReqId = webappReqId,
        };
        return _client.CallAsync(req, ct);
    }
}
