using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> HideChatJoinRequestAsync(IInputPeer peer, IInputUser userId, bool approved = false, CancellationToken ct = default)
    {
        var req = new MessagesHideChatJoinRequestFunc
        {
            Peer = peer,
            UserId = userId,
            Approved = approved,
        };
        return _client.CallAsync(req, ct);
    }
}
