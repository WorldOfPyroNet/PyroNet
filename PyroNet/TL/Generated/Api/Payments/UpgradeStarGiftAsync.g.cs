using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> UpgradeStarGiftAsync(IInputSavedStarGift stargift, bool keepOriginalDetails = false, CancellationToken ct = default)
    {
        var req = new PaymentsUpgradeStarGiftFunc
        {
            Stargift = stargift,
            KeepOriginalDetails = keepOriginalDetails,
        };
        return _client.CallAsync(req, ct);
    }
}
