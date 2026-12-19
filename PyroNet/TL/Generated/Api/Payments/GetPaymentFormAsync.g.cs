using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsPaymentForm> GetPaymentFormAsync(IInputInvoice invoice, IDataJSON? themeParams = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetPaymentFormFunc
        {
            Invoice = invoice,
            ThemeParams = themeParams,
        };
        return _client.CallAsync(req, ct);
    }
}
