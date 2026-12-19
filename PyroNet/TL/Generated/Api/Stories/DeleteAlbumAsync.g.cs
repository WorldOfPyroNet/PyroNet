using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<bool> DeleteAlbumAsync(IInputPeer peer, int albumId, CancellationToken ct = default)
    {
        var req = new StoriesDeleteAlbumFunc
        {
            Peer = peer,
            AlbumId = albumId,
        };
        return _client.CallAsync(req, ct);
    }
}
