using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> UpdatePinnedMessageAsync(IInputPeer peer, int id, bool silent = false, bool unpin = false, bool pmOneside = false, CancellationToken ct = default)
    {
        var req = new MessagesUpdatePinnedMessageFunc
        {
            Peer = peer,
            Id = id,
            Silent = silent,
            Unpin = unpin,
            PmOneside = pmOneside,
        };
        return _client.CallAsync(req, ct);
    }
}
