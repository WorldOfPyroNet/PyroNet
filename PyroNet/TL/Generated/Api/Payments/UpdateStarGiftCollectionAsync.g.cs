using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IStarGiftCollection> UpdateStarGiftCollectionAsync(IInputPeer peer, int collectionId, string? title = null, List<IInputSavedStarGift>? deleteStargift = null, List<IInputSavedStarGift>? addStargift = null, List<IInputSavedStarGift>? order = null, CancellationToken ct = default)
    {
        var req = new PaymentsUpdateStarGiftCollectionFunc
        {
            Peer = peer,
            CollectionId = collectionId,
            Title = title,
            DeleteStargift = deleteStargift,
            AddStargift = addStargift,
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
