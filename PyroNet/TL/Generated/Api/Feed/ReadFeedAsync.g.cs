using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IUpdates> ReadFeedAsync(int filterId, IFeedPosition maxPosition, CancellationToken ct = default)
    {
        var req = new FeedReadFeedFunc
        {
            FilterId = filterId,
            MaxPosition = maxPosition,
        };
        return _client.CallAsync(req, ct);
    }
}
