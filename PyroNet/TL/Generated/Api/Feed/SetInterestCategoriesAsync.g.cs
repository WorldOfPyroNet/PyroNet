using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<bool> SetInterestCategoriesAsync(List<int> categoryIds, CancellationToken ct = default)
    {
        var req = new FeedSetInterestCategoriesFunc
        {
            CategoryIds = categoryIds,
        };
        return _client.CallAsync(req, ct);
    }
}
