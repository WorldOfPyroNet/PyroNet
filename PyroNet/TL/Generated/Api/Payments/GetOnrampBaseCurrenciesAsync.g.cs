using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<List<string>> GetOnrampBaseCurrenciesAsync(string provider, string cryptoCurrency, CancellationToken ct = default)
    {
        var req = new PaymentsGetOnrampBaseCurrenciesFunc
        {
            Provider = provider,
            CryptoCurrency = cryptoCurrency,
        };
        return _client.CallAsync(req, ct);
    }
}
