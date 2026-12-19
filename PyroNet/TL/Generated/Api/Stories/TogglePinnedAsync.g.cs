using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<List<int>> TogglePinnedAsync(IInputPeer peer, List<int> id, bool pinned, CancellationToken ct = default)
    {
        var req = new StoriesTogglePinnedFunc
        {
            Peer = peer,
            Id = id,
            Pinned = pinned,
        };
        return _client.CallAsync(req, ct);
    }
}
