using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsSavedInfo> GetSavedInfoAsync(CancellationToken ct = default)
    {
        var req = new PaymentsGetSavedInfoFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
