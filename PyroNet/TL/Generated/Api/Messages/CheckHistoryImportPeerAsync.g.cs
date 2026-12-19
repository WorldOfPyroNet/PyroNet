using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesCheckedHistoryImportPeer> CheckHistoryImportPeerAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new MessagesCheckHistoryImportPeerFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
