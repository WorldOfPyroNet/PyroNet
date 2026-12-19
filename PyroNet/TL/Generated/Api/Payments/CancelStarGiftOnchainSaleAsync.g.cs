using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftOnchainSalePayload> CancelStarGiftOnchainSaleAsync(string slug, CancellationToken ct = default)
    {
        var req = new PaymentsCancelStarGiftOnchainSaleFunc
        {
            Slug = slug,
        };
        return _client.CallAsync(req, ct);
    }
}
