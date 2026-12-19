using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<bool> IncrementStoryViewsAsync(IInputPeer peer, List<int> id, CancellationToken ct = default)
    {
        var req = new StoriesIncrementStoryViewsFunc
        {
            Peer = peer,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
