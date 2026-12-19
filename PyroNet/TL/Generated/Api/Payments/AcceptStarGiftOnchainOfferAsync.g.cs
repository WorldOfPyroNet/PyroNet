using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftOnchainOfferTx> AcceptStarGiftOnchainOfferAsync(int offerMsgId, CancellationToken ct = default)
    {
        var req = new PaymentsAcceptStarGiftOnchainOfferFunc
        {
            OfferMsgId = offerMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
