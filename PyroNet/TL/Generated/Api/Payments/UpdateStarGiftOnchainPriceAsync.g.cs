using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftOnchainSalePayload> UpdateStarGiftOnchainPriceAsync(string slug, long amount, CancellationToken ct = default)
    {
        var req = new PaymentsUpdateStarGiftOnchainPriceFunc
        {
            Slug = slug,
            Amount = amount,
        };
        return _client.CallAsync(req, ct);
    }
}
