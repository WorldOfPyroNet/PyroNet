using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetUnreadReactionsAsync(IInputPeer peer, int offsetId, int addOffset, int limit, int maxId, int minId, int? topMsgId = null, IInputPeer? savedPeerId = null, CancellationToken ct = default)
    {
        var req = new MessagesGetUnreadReactionsFunc
        {
            Peer = peer,
            OffsetId = offsetId,
            AddOffset = addOffset,
            Limit = limit,
            MaxId = maxId,
            MinId = minId,
            TopMsgId = topMsgId,
            SavedPeerId = savedPeerId,
        };
        return _client.CallAsync(req, ct);
    }
}
