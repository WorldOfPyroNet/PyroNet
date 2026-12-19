using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetTypingAsync(IInputPeer peer, ISendMessageAction action, int? topMsgId = null, CancellationToken ct = default)
    {
        var req = new MessagesSetTypingFunc
        {
            Peer = peer,
            Action = action,
            TopMsgId = topMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
