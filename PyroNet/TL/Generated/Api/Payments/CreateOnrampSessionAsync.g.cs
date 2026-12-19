using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IOnrampSession> CreateOnrampSessionAsync(string provider, string cryptoCurrency, string address, string? paymentMethod = null, string? baseCurrency = null, string? baseAmount = null, string? memo = null, string? theme = null, string? successReturnUrl = null, string? failReturnUrl = null, string? cryptoAmount = null, CancellationToken ct = default)
    {
        var req = new PaymentsCreateOnrampSessionFunc
        {
            Provider = provider,
            CryptoCurrency = cryptoCurrency,
            Address = address,
            PaymentMethod = paymentMethod,
            BaseCurrency = baseCurrency,
            BaseAmount = baseAmount,
            Memo = memo,
            Theme = theme,
            SuccessReturnUrl = successReturnUrl,
            FailReturnUrl = failReturnUrl,
            CryptoAmount = cryptoAmount,
        };
        return _client.CallAsync(req, ct);
    }
}
