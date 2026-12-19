using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> BotCancelStarsSubscriptionAsync(IInputUser userId, string chargeId, bool restore = false, CancellationToken ct = default)
    {
        var req = new PaymentsBotCancelStarsSubscriptionFunc
        {
            UserId = userId,
            ChargeId = chargeId,
            Restore = restore,
        };
        return _client.CallAsync(req, ct);
    }
}
