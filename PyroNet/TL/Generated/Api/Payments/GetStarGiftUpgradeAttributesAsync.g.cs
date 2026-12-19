using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftUpgradeAttributes> GetStarGiftUpgradeAttributesAsync(long giftId, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarGiftUpgradeAttributesFunc
        {
            GiftId = giftId,
        };
        return _client.CallAsync(req, ct);
    }
}
