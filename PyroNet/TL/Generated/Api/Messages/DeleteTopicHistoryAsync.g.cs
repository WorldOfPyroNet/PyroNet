using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAffectedHistory> DeleteTopicHistoryAsync(IInputPeer peer, int topMsgId, CancellationToken ct = default)
    {
        var req = new MessagesDeleteTopicHistoryFunc
        {
            Peer = peer,
            TopMsgId = topMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
