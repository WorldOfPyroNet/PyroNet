using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> DeletePollAnswerAsync(IInputPeer peer, int msgId, byte[] option, CancellationToken ct = default)
    {
        var req = new MessagesDeletePollAnswerFunc
        {
            Peer = peer,
            MsgId = msgId,
            Option = option,
        };
        return _client.CallAsync(req, ct);
    }
}
