using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAffectedMessages> ReadHistoryAsync(IInputPeer peer, int maxId, CancellationToken ct = default)
    {
        var req = new MessagesReadHistoryFunc
        {
            Peer = peer,
            MaxId = maxId,
        };
        return _client.CallAsync(req, ct);
    }
}
