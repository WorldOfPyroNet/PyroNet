using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendScheduledMessagesAsync(IInputPeer peer, List<int> id, CancellationToken ct = default)
    {
        var req = new MessagesSendScheduledMessagesFunc
        {
            Peer = peer,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
