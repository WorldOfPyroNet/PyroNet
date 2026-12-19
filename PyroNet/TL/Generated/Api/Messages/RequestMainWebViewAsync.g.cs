using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IWebViewResult> RequestMainWebViewAsync(IInputPeer peer, IInputUser bot, string platform, bool compact = false, bool fullscreen = false, string? startParam = null, IDataJSON? themeParams = null, CancellationToken ct = default)
    {
        var req = new MessagesRequestMainWebViewFunc
        {
            Peer = peer,
            Bot = bot,
            Platform = platform,
            Compact = compact,
            Fullscreen = fullscreen,
            StartParam = startParam,
            ThemeParams = themeParams,
        };
        return _client.CallAsync(req, ct);
    }
}
