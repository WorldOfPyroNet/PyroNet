using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> ToggleStarGiftsPinnedToTopAsync(IInputPeer peer, List<IInputSavedStarGift> stargift, CancellationToken ct = default)
    {
        var req = new PaymentsToggleStarGiftsPinnedToTopFunc
        {
            Peer = peer,
            Stargift = stargift,
        };
        return _client.CallAsync(req, ct);
    }
}
