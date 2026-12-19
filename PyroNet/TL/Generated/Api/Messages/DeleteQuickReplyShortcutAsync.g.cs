using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> DeleteQuickReplyShortcutAsync(int shortcutId, CancellationToken ct = default)
    {
        var req = new MessagesDeleteQuickReplyShortcutFunc
        {
            ShortcutId = shortcutId,
        };
        return _client.CallAsync(req, ct);
    }
}
