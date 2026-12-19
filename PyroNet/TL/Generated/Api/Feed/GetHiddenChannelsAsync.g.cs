using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IFeedHiddenChannels> GetHiddenChannelsAsync(string offset, int limit, string? query = null, CancellationToken ct = default)
    {
        var req = new FeedGetHiddenChannelsFunc
        {
            Offset = offset,
            Limit = limit,
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
