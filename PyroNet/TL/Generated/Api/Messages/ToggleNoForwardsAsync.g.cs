using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> ToggleNoForwardsAsync(IInputPeer peer, bool enabled, int? requestMsgId = null, CancellationToken ct = default)
    {
        var req = new MessagesToggleNoForwardsFunc
        {
            Peer = peer,
            Enabled = enabled,
            RequestMsgId = requestMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
