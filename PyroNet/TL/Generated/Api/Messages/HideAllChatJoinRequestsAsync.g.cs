using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> HideAllChatJoinRequestsAsync(IInputPeer peer, bool approved = false, string? link = null, CancellationToken ct = default)
    {
        var req = new MessagesHideAllChatJoinRequestsFunc
        {
            Peer = peer,
            Approved = approved,
            Link = link,
        };
        return _client.CallAsync(req, ct);
    }
}
