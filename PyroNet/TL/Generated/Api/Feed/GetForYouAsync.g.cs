using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IFeedForYouFeed> GetForYouAsync(int limit, bool refresh = false, string? query = null, CancellationToken ct = default)
    {
        var req = new FeedGetForYouFunc
        {
            Limit = limit,
            Refresh = refresh,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
