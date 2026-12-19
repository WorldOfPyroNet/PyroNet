using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> SearchAsync(IInputPeer peer, string q, IMessagesFilter filter, int minDate, int maxDate, int offsetId, int addOffset, int limit, int maxId, int minId, long hash, IInputPeer? fromId = null, IInputPeer? savedPeerId = null, List<IReaction>? savedReaction = null, int? topMsgId = null, CancellationToken ct = default)
    {
        var req = new MessagesSearchFunc
        {
            Peer = peer,
            Q = q,
            Filter = filter,
            MinDate = minDate,
            MaxDate = maxDate,
            OffsetId = offsetId,
            AddOffset = addOffset,
            Limit = limit,
            MaxId = maxId,
            MinId = minId,
            Hash = hash,
            FromId = fromId,
            SavedPeerId = savedPeerId,
            SavedReaction = savedReaction,
            TopMsgId = topMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
