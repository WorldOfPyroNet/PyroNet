using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> ConvertStarGiftAsync(IInputSavedStarGift stargift, CancellationToken ct = default)
    {
        var req = new PaymentsConvertStarGiftFunc
        {
            Stargift = stargift,
        };
        return _client.CallAsync(req, ct);
    }
}
