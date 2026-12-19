using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsUniqueStarGift> GetUniqueStarGiftAsync(string slug, CancellationToken ct = default)
    {
        var req = new PaymentsGetUniqueStarGiftFunc
        {
            Slug = slug,
        };
        return _client.CallAsync(req, ct);
    }
}
