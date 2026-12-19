using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReadDiscussionAsync(IInputPeer peer, int msgId, int readMaxId, CancellationToken ct = default)
    {
        var req = new MessagesReadDiscussionFunc
        {
            Peer = peer,
            MsgId = msgId,
            ReadMaxId = readMaxId,
        };
        return _client.CallAsync(req, ct);
    }
}
