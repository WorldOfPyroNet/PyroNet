using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsUnlistedStarGifts> GetUnlistedStarGiftsAsync(List<long> giftIds, string offset, int limit, bool offerable = false, List<IStarGiftAttributeId>? attributes = null, int? giftNum = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetUnlistedStarGiftsFunc
        {
            GiftIds = giftIds,
            Offset = offset,
            Limit = limit,
            Offerable = offerable,
            Attributes = attributes,
            GiftNum = giftNum,
        };
        return _client.CallAsync(req, ct);
    }
}
