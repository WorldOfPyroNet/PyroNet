using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> AssignPlayMarketTransactionAsync(IDataJSON receipt, IInputStorePaymentPurpose purpose, CancellationToken ct = default)
    {
        var req = new PaymentsAssignPlayMarketTransactionFunc
        {
            Receipt = receipt,
            Purpose = purpose,
        };
        return _client.CallAsync(req, ct);
    }
}
