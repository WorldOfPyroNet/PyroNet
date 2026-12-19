using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsCheckedGiftCode> CheckGiftCodeAsync(string slug, CancellationToken ct = default)
    {
        var req = new PaymentsCheckGiftCodeFunc
        {
            Slug = slug,
        };
        return _client.CallAsync(req, ct);
    }
}
