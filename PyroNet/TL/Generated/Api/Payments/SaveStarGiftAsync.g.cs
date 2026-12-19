using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> SaveStarGiftAsync(IInputSavedStarGift stargift, bool unsave = false, CancellationToken ct = default)
    {
        var req = new PaymentsSaveStarGiftFunc
        {
            Stargift = stargift,
            Unsave = unsave,
        };
        return _client.CallAsync(req, ct);
    }
}
