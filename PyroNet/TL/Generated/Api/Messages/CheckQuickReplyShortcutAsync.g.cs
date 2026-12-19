using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> CheckQuickReplyShortcutAsync(string shortcut, CancellationToken ct = default)
    {
        var req = new MessagesCheckQuickReplyShortcutFunc
        {
            Shortcut = shortcut,
        };
        return _client.CallAsync(req, ct);
    }
}
