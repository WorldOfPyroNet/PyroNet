using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> ReorderPinnedForumTopicsAsync(IInputPeer peer, List<int> order, bool force = false, CancellationToken ct = default)
    {
        var req = new MessagesReorderPinnedForumTopicsFunc
        {
            Peer = peer,
            Order = order,
            Force = force,
        };
        return _client.CallAsync(req, ct);
    }
}
