using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoriesAlbums> GetAlbumsAsync(IInputPeer peer, long hash, CancellationToken ct = default)
    {
        var req = new StoriesGetAlbumsFunc
        {
            Peer = peer,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
