using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IWebViewResult> RequestSimpleWebViewAsync(IInputUser bot, string platform, bool fromSwitchWebview = false, bool fromSideMenu = false, bool compact = false, bool fullscreen = false, string? url = null, string? startParam = null, IDataJSON? themeParams = null, CancellationToken ct = default)
    {
        var req = new MessagesRequestSimpleWebViewFunc
        {
            Bot = bot,
            Platform = platform,
            FromSwitchWebview = fromSwitchWebview,
            FromSideMenu = fromSideMenu,
            Compact = compact,
            Fullscreen = fullscreen,
            Url = url,
            StartParam = startParam,
            ThemeParams = themeParams,
        };
        return _client.CallAsync(req, ct);
    }
}
