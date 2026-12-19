using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoryAlbum> UpdateAlbumAsync(IInputPeer peer, int albumId, string? title = null, List<int>? deleteStories = null, List<int>? addStories = null, List<int>? order = null, CancellationToken ct = default)
    {
        var req = new StoriesUpdateAlbumFunc
        {
            Peer = peer,
            AlbumId = albumId,
            Title = title,
            DeleteStories = deleteStories,
            AddStories = addStories,
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
