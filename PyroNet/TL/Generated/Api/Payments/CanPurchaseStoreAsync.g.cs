using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> CanPurchaseStoreAsync(IInputStorePaymentPurpose purpose, CancellationToken ct = default)
    {
        var req = new PaymentsCanPurchaseStoreFunc
        {
            Purpose = purpose,
        };
        return _client.CallAsync(req, ct);
    }
}
