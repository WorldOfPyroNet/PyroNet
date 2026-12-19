using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IOnrampQuote> GetOnrampQuoteAsync(string provider, string cryptoCurrency, string baseCurrency, string? baseAmount = null, string? cryptoAmount = null, string? paymentMethod = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetOnrampQuoteFunc
        {
            Provider = provider,
            CryptoCurrency = cryptoCurrency,
            BaseCurrency = baseCurrency,
            BaseAmount = baseAmount,
            CryptoAmount = cryptoAmount,
            PaymentMethod = paymentMethod,
        };
        return _client.CallAsync(req, ct);
    }
}
