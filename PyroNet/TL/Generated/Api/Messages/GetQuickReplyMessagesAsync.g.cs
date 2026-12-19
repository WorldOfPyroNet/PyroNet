using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetQuickReplyMessagesAsync(int shortcutId, long hash, List<int>? id = null, CancellationToken ct = default)
    {
        var req = new MessagesGetQuickReplyMessagesFunc
        {
            ShortcutId = shortcutId,
            Hash = hash,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
