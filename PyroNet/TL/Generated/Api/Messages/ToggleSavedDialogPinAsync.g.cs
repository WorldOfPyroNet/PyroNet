using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ToggleSavedDialogPinAsync(IInputDialogPeer peer, bool pinned = false, CancellationToken ct = default)
    {
        var req = new MessagesToggleSavedDialogPinFunc
        {
            Peer = peer,
            Pinned = pinned,
        };
        return _client.CallAsync(req, ct);
    }
}
