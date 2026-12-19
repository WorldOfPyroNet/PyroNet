using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsCurrencyRates> GetCurrencyRatesAsync(CancellationToken ct = default)
    {
        var req = new PaymentsGetCurrencyRatesFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
