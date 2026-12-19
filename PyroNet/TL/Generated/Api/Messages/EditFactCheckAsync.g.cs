using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> EditFactCheckAsync(IInputPeer peer, int msgId, ITextWithEntities text, CancellationToken ct = default)
    {
        var req = new MessagesEditFactCheckFunc
        {
            Peer = peer,
            MsgId = msgId,
            Text = text,
        };
        return _client.CallAsync(req, ct);
    }
}
