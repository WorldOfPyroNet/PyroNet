using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ProlongWebViewAsync(IInputPeer peer, IInputUser bot, long queryId, bool silent = false, IInputReplyTo? replyTo = null, IInputPeer? sendAs = null, CancellationToken ct = default)
    {
        var req = new MessagesProlongWebViewFunc
        {
            Peer = peer,
            Bot = bot,
            QueryId = queryId,
            Silent = silent,
            ReplyTo = replyTo,
            SendAs = sendAs,
        };
        return _client.CallAsync(req, ct);
    }
}
