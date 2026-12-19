using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> ReorderStarGiftCollectionsAsync(IInputPeer peer, List<int> order, CancellationToken ct = default)
    {
        var req = new PaymentsReorderStarGiftCollectionsFunc
        {
            Peer = peer,
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
