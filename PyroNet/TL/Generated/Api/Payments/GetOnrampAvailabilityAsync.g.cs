using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IOnrampAvailability> GetOnrampAvailabilityAsync(string provider, string cryptoCurrency, string? baseCurrency = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetOnrampAvailabilityFunc
        {
            Provider = provider,
            CryptoCurrency = cryptoCurrency,
            BaseCurrency = baseCurrency,
        };
        return _client.CallAsync(req, ct);
    }
}
