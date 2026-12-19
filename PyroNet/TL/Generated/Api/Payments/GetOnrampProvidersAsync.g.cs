using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<List<IOnrampProviderInfo>> GetOnrampProvidersAsync(string? cryptoCurrency = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetOnrampProvidersFunc
        {
            CryptoCurrency = cryptoCurrency,
        };
        return _client.CallAsync(req, ct);
    }
}
