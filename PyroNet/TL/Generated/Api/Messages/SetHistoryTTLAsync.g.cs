using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SetHistoryTTLAsync(IInputPeer peer, int period, CancellationToken ct = default)
    {
        var req = new MessagesSetHistoryTTLFunc
        {
            Peer = peer,
            Period = period,
        };
        return _client.CallAsync(req, ct);
    }
}
