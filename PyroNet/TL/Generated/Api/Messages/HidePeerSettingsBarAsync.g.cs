using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> HidePeerSettingsBarAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new MessagesHidePeerSettingsBarFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
