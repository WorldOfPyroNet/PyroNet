using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IWebViewResult> RequestChatJoinWebViewAsync(long queryId, string platform, IDataJSON? themeParams = null, CancellationToken ct = default)
    {
        var req = new MessagesRequestChatJoinWebViewFunc
        {
            QueryId = queryId,
            Platform = platform,
            ThemeParams = themeParams,
        };
        return _client.CallAsync(req, ct);
    }
}
