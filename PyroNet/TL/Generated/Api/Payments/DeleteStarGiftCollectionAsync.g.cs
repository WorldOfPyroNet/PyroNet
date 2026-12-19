using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> DeleteStarGiftCollectionAsync(IInputPeer peer, int collectionId, CancellationToken ct = default)
    {
        var req = new PaymentsDeleteStarGiftCollectionFunc
        {
            Peer = peer,
            CollectionId = collectionId,
        };
        return _client.CallAsync(req, ct);
    }
}
