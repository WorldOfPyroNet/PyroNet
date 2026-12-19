using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<bool> ReorderAlbumsAsync(IInputPeer peer, List<int> order, CancellationToken ct = default)
    {
        var req = new StoriesReorderAlbumsFunc
        {
            Peer = peer,
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
