using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> GetExtendedMediaAsync(IInputPeer peer, List<int> id, CancellationToken ct = default)
    {
        var req = new MessagesGetExtendedMediaFunc
        {
            Peer = peer,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
