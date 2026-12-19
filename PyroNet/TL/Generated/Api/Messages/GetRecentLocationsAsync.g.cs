using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetRecentLocationsAsync(IInputPeer peer, int limit, long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetRecentLocationsFunc
        {
            Peer = peer,
            Limit = limit,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
