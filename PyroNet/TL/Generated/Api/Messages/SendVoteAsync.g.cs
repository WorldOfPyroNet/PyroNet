using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendVoteAsync(IInputPeer peer, int msgId, List<byte[]> options, CancellationToken ct = default)
    {
        var req = new MessagesSendVoteFunc
        {
            Peer = peer,
            MsgId = msgId,
            Options = options,
        };
        return _client.CallAsync(req, ct);
    }
}
