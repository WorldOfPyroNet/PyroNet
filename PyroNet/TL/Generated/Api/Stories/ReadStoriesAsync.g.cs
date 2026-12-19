using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<List<int>> ReadStoriesAsync(IInputPeer peer, int maxId, CancellationToken ct = default)
    {
        var req = new StoriesReadStoriesFunc
        {
            Peer = peer,
            MaxId = maxId,
        };
        return _client.CallAsync(req, ct);
    }
}
