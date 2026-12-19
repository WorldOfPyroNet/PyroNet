using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IStarGiftCollection> CreateStarGiftCollectionAsync(IInputPeer peer, string title, List<IInputSavedStarGift> stargift, CancellationToken ct = default)
    {
        var req = new PaymentsCreateStarGiftCollectionFunc
        {
            Peer = peer,
            Title = title,
            Stargift = stargift,
        };
        return _client.CallAsync(req, ct);
    }
}
