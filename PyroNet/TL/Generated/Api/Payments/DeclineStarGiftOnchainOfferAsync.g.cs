using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> DeclineStarGiftOnchainOfferAsync(int offerMsgId, CancellationToken ct = default)
    {
        var req = new PaymentsDeclineStarGiftOnchainOfferFunc
        {
            OfferMsgId = offerMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
