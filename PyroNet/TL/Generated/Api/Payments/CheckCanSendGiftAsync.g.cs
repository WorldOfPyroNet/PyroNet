using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsCheckCanSendGiftResult> CheckCanSendGiftAsync(long giftId, CancellationToken ct = default)
    {
        var req = new PaymentsCheckCanSendGiftFunc
        {
            GiftId = giftId,
        };
        return _client.CallAsync(req, ct);
    }
}
