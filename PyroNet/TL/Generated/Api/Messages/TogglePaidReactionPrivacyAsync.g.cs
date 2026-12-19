using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> TogglePaidReactionPrivacyAsync(IInputPeer peer, int msgId, IPaidReactionPrivacy @private, CancellationToken ct = default)
    {
        var req = new MessagesTogglePaidReactionPrivacyFunc
        {
            Peer = peer,
            MsgId = msgId,
            Private = @private,
        };
        return _client.CallAsync(req, ct);
    }
}
