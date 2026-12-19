using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoriesPeerStories> GetPeerStoriesAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new StoriesGetPeerStoriesFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
