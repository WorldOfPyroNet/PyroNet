using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsPaymentResult> SendPaymentFormAsync(long formId, IInputInvoice invoice, IInputPaymentCredentials credentials, string? requestedInfoId = null, string? shippingOptionId = null, long? tipAmount = null, CancellationToken ct = default)
    {
        var req = new PaymentsSendPaymentFormFunc
        {
            FormId = formId,
            Invoice = invoice,
            Credentials = credentials,
            RequestedInfoId = requestedInfoId,
            ShippingOptionId = shippingOptionId,
            TipAmount = tipAmount,
        };
        return _client.CallAsync(req, ct);
    }
}
