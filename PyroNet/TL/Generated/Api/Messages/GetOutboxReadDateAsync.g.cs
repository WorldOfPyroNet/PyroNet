using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IOutboxReadDate> GetOutboxReadDateAsync(IInputPeer peer, int msgId, CancellationToken ct = default)
    {
        var req = new MessagesGetOutboxReadDateFunc
        {
            Peer = peer,
            MsgId = msgId,
        };
        return _client.CallAsync(req, ct);
    }
}
