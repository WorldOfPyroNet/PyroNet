using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IWebViewResult> RequestWebViewAsync(IInputPeer peer, IInputUser bot, string platform, bool fromBotMenu = false, bool silent = false, bool compact = false, bool fullscreen = false, string? url = null, string? startParam = null, IDataJSON? themeParams = null, IInputReplyTo? replyTo = null, IInputPeer? sendAs = null, CancellationToken ct = default)
    {
        var req = new MessagesRequestWebViewFunc
        {
            Peer = peer,
            Bot = bot,
            Platform = platform,
            FromBotMenu = fromBotMenu,
            Silent = silent,
            Compact = compact,
            Fullscreen = fullscreen,
            Url = url,
            StartParam = startParam,
            ThemeParams = themeParams,
            ReplyTo = replyTo,
            SendAs = sendAs,
        };
        return _client.CallAsync(req, ct);
    }
}
