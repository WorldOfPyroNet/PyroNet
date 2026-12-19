using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> DeleteStarGiftAsync(IInputSavedStarGift stargift, CancellationToken ct = default)
    {
        var req = new PaymentsDeleteStarGiftFunc
        {
            Stargift = stargift,
        };
        return _client.CallAsync(req, ct);
    }
}
