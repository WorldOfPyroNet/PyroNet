using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IFeedInterestCategories> GetInterestCategoriesAsync(long hash, CancellationToken ct = default)
    {
        var req = new FeedGetInterestCategoriesFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
