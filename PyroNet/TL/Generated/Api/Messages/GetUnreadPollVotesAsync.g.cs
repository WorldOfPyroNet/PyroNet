using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetUnreadPollVotesAsync(IInputPeer peer, int offsetId, int addOffset, int limit, int maxId, int minId, int? topMsgId = null, CancellationToken ct = default)
    {
        var req = new MessagesGetUnreadPollVotesFunc
        {
            Peer = peer,
            OffsetId = offsetId,
            AddOffset = addOffset,
            Limit = limit,
            MaxId = maxId,
            MinId = minId,
            TopMsgId = topMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
