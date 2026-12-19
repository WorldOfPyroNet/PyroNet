using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendPaidReactionAsync(IInputPeer peer, int msgId, int count, long randomId, IPaidReactionPrivacy? @private = null, CancellationToken ct = default)
    {
        var req = new MessagesSendPaidReactionFunc
        {
            Peer = peer,
            MsgId = msgId,
            Count = count,
            RandomId = randomId,
            Private = @private,
        };
        return _client.CallAsync(req, ct);
    }
}
