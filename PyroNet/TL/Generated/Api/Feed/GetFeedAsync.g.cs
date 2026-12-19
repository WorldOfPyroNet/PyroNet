using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IFeedFeedMessages> GetFeedAsync(int filterId, int addOffset, int limit, long hash, bool offsetToMaxRead = false, IFeedSourcesSettings? settings = null, IFeedPosition? offsetPosition = null, IFeedPosition? maxPosition = null, IFeedPosition? minPosition = null, CancellationToken ct = default)
    {
        var req = new FeedGetFeedFunc
        {
            FilterId = filterId,
            AddOffset = addOffset,
            Limit = limit,
            Hash = hash,
            OffsetToMaxRead = offsetToMaxRead,
            Settings = settings,
            OffsetPosition = offsetPosition,
            MaxPosition = maxPosition,
            MinPosition = minPosition,
        };
        return _client.CallAsync(req, ct);
    }
}
