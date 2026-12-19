using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftAuctionAcquiredGifts> GetStarGiftAuctionAcquiredGiftsAsync(long giftId, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarGiftAuctionAcquiredGiftsFunc
        {
            GiftId = giftId,
        };
        return _client.CallAsync(req, ct);
    }
}
