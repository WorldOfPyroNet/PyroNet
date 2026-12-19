using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> ApplyGiftCodeAsync(string slug, CancellationToken ct = default)
    {
        var req = new PaymentsApplyGiftCodeFunc
        {
            Slug = slug,
        };
        return _client.CallAsync(req, ct);
    }
}
