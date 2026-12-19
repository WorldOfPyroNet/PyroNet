using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsSavedStarGifts> GetSavedStarGiftsAsync(IInputPeer peer, string offset, int limit, bool excludeUnsaved = false, bool excludeSaved = false, bool excludeUnlimited = false, bool excludeUnique = false, bool sortByValue = false, bool excludeUpgradable = false, bool excludeUnupgradable = false, bool peerColorAvailable = false, bool excludeHosted = false, int? collectionId = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetSavedStarGiftsFunc
        {
            Peer = peer,
            Offset = offset,
            Limit = limit,
            ExcludeUnsaved = excludeUnsaved,
            ExcludeSaved = excludeSaved,
            ExcludeUnlimited = excludeUnlimited,
            ExcludeUnique = excludeUnique,
            SortByValue = sortByValue,
            ExcludeUpgradable = excludeUpgradable,
            ExcludeUnupgradable = excludeUnupgradable,
            PeerColorAvailable = peerColorAvailable,
            ExcludeHosted = excludeHosted,
            CollectionId = collectionId,
        };
        return _client.CallAsync(req, ct);
    }
}
