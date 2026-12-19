using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUser> GetFutureChatCreatorAfterLeaveAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new MessagesGetFutureChatCreatorAfterLeaveFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
