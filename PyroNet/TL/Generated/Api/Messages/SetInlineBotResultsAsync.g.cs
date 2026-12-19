using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetInlineBotResultsAsync(long queryId, List<IInputBotInlineResult> results, int cacheTime, bool gallery = false, bool @private = false, string? nextOffset = null, IInlineBotSwitchPM? switchPm = null, IInlineBotWebView? switchWebview = null, CancellationToken ct = default)
    {
        var req = new MessagesSetInlineBotResultsFunc
        {
            QueryId = queryId,
            Results = results,
            CacheTime = cacheTime,
            Gallery = gallery,
            Private = @private,
            NextOffset = nextOffset,
            SwitchPm = switchPm,
            SwitchWebview = switchWebview,
        };
        return _client.CallAsync(req, ct);
    }
}
