using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendQuickReplyMessagesAsync(IInputPeer peer, int shortcutId, List<int> id, List<long> randomId, CancellationToken ct = default)
    {
        var req = new MessagesSendQuickReplyMessagesFunc
        {
            Peer = peer,
            ShortcutId = shortcutId,
            Id = id,
            RandomId = randomId,
        };
        return _client.CallAsync(req, ct);
    }
}
