using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesForumTopics> GetForumTopicsAsync(IInputPeer peer, int offsetDate, int offsetId, int offsetTopic, int limit, string? q = null, long? iconEmojiId = null, bool? closed = null, CancellationToken ct = default)
    {
        var req = new MessagesGetForumTopicsFunc
        {
            Peer = peer,
            OffsetDate = offsetDate,
            OffsetId = offsetId,
            OffsetTopic = offsetTopic,
            Limit = limit,
            Q = q,
            IconEmojiId = iconEmojiId,
            Closed = closed,
        };
        return _client.CallAsync(req, ct);
    }
}
