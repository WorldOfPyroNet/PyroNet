using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesMessages> SearchPostsAsync(int offsetRate, IInputPeer offsetPeer, int offsetId, int limit, string? hashtag = null, string? query = null, long? allowPaidStars = null, CancellationToken ct = default)
    {
        var req = new ChannelsSearchPostsFunc
        {
            OffsetRate = offsetRate,
            OffsetPeer = offsetPeer,
            OffsetId = offsetId,
            Limit = limit,
            Hashtag = hashtag,
            Query = query,
            AllowPaidStars = allowPaidStars,
        };
        return _client.CallAsync(req, ct);
    }
}
