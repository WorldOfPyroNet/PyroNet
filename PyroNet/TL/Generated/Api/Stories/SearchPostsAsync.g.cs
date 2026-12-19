using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoriesFoundStories> SearchPostsAsync(string offset, int limit, string? hashtag = null, IMediaArea? area = null, IInputPeer? peer = null, CancellationToken ct = default)
    {
        var req = new StoriesSearchPostsFunc
        {
            Offset = offset,
            Limit = limit,
            Hashtag = hashtag,
            Area = area,
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
