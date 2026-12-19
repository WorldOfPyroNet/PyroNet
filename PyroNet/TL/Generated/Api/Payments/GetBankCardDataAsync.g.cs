using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsBankCardData> GetBankCardDataAsync(string number, CancellationToken ct = default)
    {
        var req = new PaymentsGetBankCardDataFunc
        {
            Number = number,
        };
        return _client.CallAsync(req, ct);
    }
}
