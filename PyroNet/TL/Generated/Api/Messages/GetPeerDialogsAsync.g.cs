using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesPeerDialogs> GetPeerDialogsAsync(List<IInputDialogPeer> peers, CancellationToken ct = default)
    {
        var req = new MessagesGetPeerDialogsFunc
        {
            Peers = peers,
        };
        return _client.CallAsync(req, ct);
    }
}
