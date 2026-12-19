using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftUpgradePreview> GetStarGiftUpgradePreviewAsync(long giftId, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarGiftUpgradePreviewFunc
        {
            GiftId = giftId,
        };
        return _client.CallAsync(req, ct);
    }
}
