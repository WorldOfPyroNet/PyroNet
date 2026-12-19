using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsValidatedRequestedInfo> ValidateRequestedInfoAsync(IInputInvoice invoice, IPaymentRequestedInfo info, bool save = false, CancellationToken ct = default)
    {
        var req = new PaymentsValidateRequestedInfoFunc
        {
            Invoice = invoice,
            Info = info,
            Save = save,
        };
        return _client.CallAsync(req, ct);
    }
}
