using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> ResolveStarGiftOfferAsync(int offerMsgId, bool decline = false, CancellationToken ct = default)
    {
        var req = new PaymentsResolveStarGiftOfferFunc
        {
            OfferMsgId = offerMsgId,
            Decline = decline,
        };
        return _client.CallAsync(req, ct);
    }
}
