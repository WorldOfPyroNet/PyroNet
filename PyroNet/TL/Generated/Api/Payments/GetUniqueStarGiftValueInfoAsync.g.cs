using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsUniqueStarGiftValueInfo> GetUniqueStarGiftValueInfoAsync(string slug, CancellationToken ct = default)
    {
        var req = new PaymentsGetUniqueStarGiftValueInfoFunc
        {
            Slug = slug,
        };
        return _client.CallAsync(req, ct);
    }
}
