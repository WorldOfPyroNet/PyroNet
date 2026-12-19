using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendScreenshotNotificationAsync(IInputPeer peer, IInputReplyTo replyTo, long randomId, CancellationToken ct = default)
    {
        var req = new MessagesSendScreenshotNotificationFunc
        {
            Peer = peer,
            ReplyTo = replyTo,
            RandomId = randomId,
        };
        return _client.CallAsync(req, ct);
    }
}
