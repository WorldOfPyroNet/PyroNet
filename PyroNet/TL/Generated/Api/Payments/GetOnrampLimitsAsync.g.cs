using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IOnrampLimits> GetOnrampLimitsAsync(string provider, string cryptoCurrency, string baseCurrency, string? paymentMethod = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetOnrampLimitsFunc
        {
            Provider = provider,
            CryptoCurrency = cryptoCurrency,
            BaseCurrency = baseCurrency,
            PaymentMethod = paymentMethod,
        };
        return _client.CallAsync(req, ct);
    }
}
