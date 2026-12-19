using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> UpdatePinnedForumTopicAsync(IInputPeer peer, int topicId, bool pinned, CancellationToken ct = default)
    {
        var req = new MessagesUpdatePinnedForumTopicFunc
        {
            Peer = peer,
            TopicId = topicId,
            Pinned = pinned,
        };
        return _client.CallAsync(req, ct);
    }
}
