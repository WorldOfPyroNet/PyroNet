using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetRepliesAsync(IInputPeer peer, int msgId, int offsetId, int offsetDate, int addOffset, int limit, int maxId, int minId, long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetRepliesFunc
        {
            Peer = peer,
            MsgId = msgId,
            OffsetId = offsetId,
            OffsetDate = offsetDate,
            AddOffset = addOffset,
            Limit = limit,
            MaxId = maxId,
            MinId = minId,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
