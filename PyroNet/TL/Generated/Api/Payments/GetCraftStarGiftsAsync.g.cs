using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsSavedStarGifts> GetCraftStarGiftsAsync(long giftId, string offset, int limit, CancellationToken ct = default)
    {
        var req = new PaymentsGetCraftStarGiftsFunc
        {
            GiftId = giftId,
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
