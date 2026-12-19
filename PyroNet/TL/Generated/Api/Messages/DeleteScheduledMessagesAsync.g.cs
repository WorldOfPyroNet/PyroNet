using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> DeleteScheduledMessagesAsync(IInputPeer peer, List<int> id, CancellationToken ct = default)
    {
        var req = new MessagesDeleteScheduledMessagesFunc
        {
            Peer = peer,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
