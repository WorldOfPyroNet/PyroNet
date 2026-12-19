using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> ClearSavedInfoAsync(bool credentials = false, bool info = false, CancellationToken ct = default)
    {
        var req = new PaymentsClearSavedInfoFunc
        {
            Credentials = credentials,
            Info = info,
        };
        return _client.CallAsync(req, ct);
    }
}
