using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IWebViewResult> RequestAppWebViewAsync(IInputPeer peer, IInputBotApp app, string platform, bool writeAllowed = false, bool compact = false, bool fullscreen = false, string? startParam = null, IDataJSON? themeParams = null, CancellationToken ct = default)
    {
        var req = new MessagesRequestAppWebViewFunc
        {
            Peer = peer,
            App = app,
            Platform = platform,
            WriteAllowed = writeAllowed,
            Compact = compact,
            Fullscreen = fullscreen,
            StartParam = startParam,
            ThemeParams = themeParams,
        };
        return _client.CallAsync(req, ct);
    }
}
