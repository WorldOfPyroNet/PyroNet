using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> AddPollAnswerAsync(IInputPeer peer, int msgId, IPollAnswer answer, CancellationToken ct = default)
    {
        var req = new MessagesAddPollAnswerFunc
        {
            Peer = peer,
            MsgId = msgId,
            Answer = answer,
        };
        return _client.CallAsync(req, ct);
    }
}
