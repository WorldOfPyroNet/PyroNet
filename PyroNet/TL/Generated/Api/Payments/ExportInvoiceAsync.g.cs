using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsExportedInvoice> ExportInvoiceAsync(IInputMedia invoiceMedia, CancellationToken ct = default)
    {
        var req = new PaymentsExportInvoiceFunc
        {
            InvoiceMedia = invoiceMedia,
        };
        return _client.CallAsync(req, ct);
    }
}
