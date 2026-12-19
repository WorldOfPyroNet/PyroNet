using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<bool> LikePostAsync(IInputPeer peer, int msgId, CancellationToken ct = default)
    {
        var req = new FeedLikePostFunc
        {
            Peer = peer,
            MsgId = msgId,
        };
        return _client.CallAsync(req, ct);
    }
}
