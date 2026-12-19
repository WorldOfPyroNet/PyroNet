using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<bool> HidePromoDataAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new HelpHidePromoDataFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
