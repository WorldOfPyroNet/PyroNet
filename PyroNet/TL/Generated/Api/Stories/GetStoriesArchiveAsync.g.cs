using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoriesStories> GetStoriesArchiveAsync(IInputPeer peer, int offsetId, int limit, CancellationToken ct = default)
    {
        var req = new StoriesGetStoriesArchiveFunc
        {
            Peer = peer,
            OffsetId = offsetId,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
