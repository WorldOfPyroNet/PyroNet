using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> AssignAppStoreTransactionAsync(byte[] receipt, IInputStorePaymentPurpose purpose, CancellationToken ct = default)
    {
        var req = new PaymentsAssignAppStoreTransactionFunc
        {
            Receipt = receipt,
            Purpose = purpose,
        };
        return _client.CallAsync(req, ct);
    }
}
