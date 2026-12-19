using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IFeedSettings> SetExpandedViewAsync(bool expandedView, CancellationToken ct = default)
    {
        var req = new FeedSetExpandedViewFunc
        {
            ExpandedView = expandedView,
        };
        return _client.CallAsync(req, ct);
    }
}
