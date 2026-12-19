using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftOnchainOfferTx> CancelStarGiftOnchainOfferAsync(int offerMsgId, CancellationToken ct = default)
    {
        var req = new PaymentsCancelStarGiftOnchainOfferFunc
        {
            OfferMsgId = offerMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
