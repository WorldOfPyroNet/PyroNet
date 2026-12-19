using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAffectedHistory> ReadMentionsAsync(IInputPeer peer, int? topMsgId = null, CancellationToken ct = default)
    {
        var req = new MessagesReadMentionsFunc
        {
            Peer = peer,
            TopMsgId = topMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
