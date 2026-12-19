using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> EditQuickReplyShortcutAsync(int shortcutId, string shortcut, CancellationToken ct = default)
    {
        var req = new MessagesEditQuickReplyShortcutFunc
        {
            ShortcutId = shortcutId,
            Shortcut = shortcut,
        };
        return _client.CallAsync(req, ct);
    }
}
