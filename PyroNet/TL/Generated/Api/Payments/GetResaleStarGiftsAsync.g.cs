using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsResaleStarGifts> GetResaleStarGiftsAsync(long giftId, string offset, int limit, bool sortByPrice = false, bool sortByNum = false, bool forCraft = false, bool starsOnly = false, bool tonOnly = false, bool fragmentOnly = false, long? attributesHash = null, List<IStarGiftAttributeId>? attributes = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetResaleStarGiftsFunc
        {
            GiftId = giftId,
            Offset = offset,
            Limit = limit,
            SortByPrice = sortByPrice,
            SortByNum = sortByNum,
            ForCraft = forCraft,
            StarsOnly = starsOnly,
            TonOnly = tonOnly,
            FragmentOnly = fragmentOnly,
            AttributesHash = attributesHash,
            Attributes = attributes,
        };
        return _client.CallAsync(req, ct);
    }
}
