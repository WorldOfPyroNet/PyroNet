using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsPaymentResult> SendStarsFormAsync(long formId, IInputInvoice invoice, CancellationToken ct = default)
    {
        var req = new PaymentsSendStarsFormFunc
        {
            FormId = formId,
            Invoice = invoice,
        };
        return _client.CallAsync(req, ct);
    }
}
