using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<List<IStarsGiveawayOption>> GetStarsGiveawayOptionsAsync(CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsGiveawayOptionsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
