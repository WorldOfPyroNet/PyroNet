using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoriesStories> GetAlbumStoriesAsync(IInputPeer peer, int albumId, int offset, int limit, CancellationToken ct = default)
    {
        var req = new StoriesGetAlbumStoriesFunc
        {
            Peer = peer,
            AlbumId = albumId,
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
