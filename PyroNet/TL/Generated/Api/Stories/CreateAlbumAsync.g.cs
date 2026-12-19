using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoryAlbum> CreateAlbumAsync(IInputPeer peer, string title, List<int> stories, CancellationToken ct = default)
    {
        var req = new StoriesCreateAlbumFunc
        {
            Peer = peer,
            Title = title,
            Stories = stories,
        };
        return _client.CallAsync(req, ct);
    }
}
