using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftOnchainOfferTx> SendStarGiftOnchainOfferAsync(string slug, long amount, int duration, long randomId, CancellationToken ct = default)
    {
        var req = new PaymentsSendStarGiftOnchainOfferFunc
        {
            Slug = slug,
            Amount = amount,
            Duration = duration,
            RandomId = randomId,
        };
        return _client.CallAsync(req, ct);
    }
}
