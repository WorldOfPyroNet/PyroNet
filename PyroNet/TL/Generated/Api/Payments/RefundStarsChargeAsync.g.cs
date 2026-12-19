using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> RefundStarsChargeAsync(IInputUser userId, string chargeId, CancellationToken ct = default)
    {
        var req = new PaymentsRefundStarsChargeFunc
        {
            UserId = userId,
            ChargeId = chargeId,
        };
        return _client.CallAsync(req, ct);
    }
}
