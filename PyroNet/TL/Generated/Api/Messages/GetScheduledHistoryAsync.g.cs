using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetScheduledHistoryAsync(IInputPeer peer, long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetScheduledHistoryFunc
        {
            Peer = peer,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
