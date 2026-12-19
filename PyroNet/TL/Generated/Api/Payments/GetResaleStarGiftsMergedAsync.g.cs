using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsResaleStarGifts> GetResaleStarGiftsMergedAsync(List<long> giftIds, string offset, int limit, bool sortByPrice = false, bool sortByNum = false, bool sortDesc = false, bool starsOnly = false, bool tonOnly = false, long? attributesHash = null, List<IStarGiftAttributeId>? attributes = null, string? query = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetResaleStarGiftsMergedFunc
        {
            GiftIds = giftIds,
            Offset = offset,
            Limit = limit,
            SortByPrice = sortByPrice,
            SortByNum = sortByNum,
            SortDesc = sortDesc,
            StarsOnly = starsOnly,
            TonOnly = tonOnly,
            AttributesHash = attributesHash,
            Attributes = attributes,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
