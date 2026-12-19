using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> DeleteQuickReplyMessagesAsync(int shortcutId, List<int> id, CancellationToken ct = default)
    {
        var req = new MessagesDeleteQuickReplyMessagesFunc
        {
            ShortcutId = shortcutId,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
