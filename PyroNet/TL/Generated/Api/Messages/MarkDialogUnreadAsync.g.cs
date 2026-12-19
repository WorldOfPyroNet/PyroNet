using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> MarkDialogUnreadAsync(IInputDialogPeer peer, bool unread = false, IInputPeer? parentPeer = null, CancellationToken ct = default)
    {
        var req = new MessagesMarkDialogUnreadFunc
        {
            Peer = peer,
            Unread = unread,
            ParentPeer = parentPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
