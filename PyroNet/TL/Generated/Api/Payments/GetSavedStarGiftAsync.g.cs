using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsSavedStarGifts> GetSavedStarGiftAsync(List<IInputSavedStarGift> stargift, CancellationToken ct = default)
    {
        var req = new PaymentsGetSavedStarGiftFunc
        {
            Stargift = stargift,
        };
        return _client.CallAsync(req, ct);
    }
}
