using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesForumTopics> GetForumTopicsByIDAsync(IInputPeer peer, List<int> topics, CancellationToken ct = default)
    {
        var req = new MessagesGetForumTopicsByIDFunc
        {
            Peer = peer,
            Topics = topics,
        };
        return _client.CallAsync(req, ct);
    }
}
