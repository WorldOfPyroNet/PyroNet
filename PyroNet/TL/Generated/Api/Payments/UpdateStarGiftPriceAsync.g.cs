using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> UpdateStarGiftPriceAsync(IInputSavedStarGift stargift, IStarsAmount resellAmount, CancellationToken ct = default)
    {
        var req = new PaymentsUpdateStarGiftPriceFunc
        {
            Stargift = stargift,
            ResellAmount = resellAmount,
        };
        return _client.CallAsync(req, ct);
    }
}
