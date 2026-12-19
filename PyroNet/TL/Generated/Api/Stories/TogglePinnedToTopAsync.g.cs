using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<bool> TogglePinnedToTopAsync(IInputPeer peer, List<int> id, CancellationToken ct = default)
    {
        var req = new StoriesTogglePinnedToTopFunc
        {
            Peer = peer,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
