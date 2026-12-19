using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> EditForumTopicAsync(IInputPeer peer, int topicId, string? title = null, long? iconEmojiId = null, bool? closed = null, bool? hidden = null, CancellationToken ct = default)
    {
        var req = new MessagesEditForumTopicFunc
        {
            Peer = peer,
            TopicId = topicId,
            Title = title,
            IconEmojiId = iconEmojiId,
            Closed = closed,
            Hidden = hidden,
        };
        return _client.CallAsync(req, ct);
    }
}
