using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAffectedHistory> UnpinAllMessagesAsync(IInputPeer peer, int? topMsgId = null, IInputPeer? savedPeerId = null, CancellationToken ct = default)
    {
        var req = new MessagesUnpinAllMessagesFunc
        {
            Peer = peer,
            TopMsgId = topMsgId,
            SavedPeerId = savedPeerId,
        };
        return _client.CallAsync(req, ct);
    }
}
