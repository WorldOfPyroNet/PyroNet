using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> TogglePeerTranslationsAsync(IInputPeer peer, bool disabled = false, CancellationToken ct = default)
    {
        var req = new MessagesTogglePeerTranslationsFunc
        {
            Peer = peer,
            Disabled = disabled,
        };
        return _client.CallAsync(req, ct);
    }
}
