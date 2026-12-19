using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftCollections> GetStarGiftCollectionsAsync(IInputPeer peer, long hash, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarGiftCollectionsFunc
        {
            Peer = peer,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
