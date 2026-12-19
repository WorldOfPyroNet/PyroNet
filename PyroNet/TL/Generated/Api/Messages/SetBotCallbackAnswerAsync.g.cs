using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetBotCallbackAnswerAsync(long queryId, int cacheTime, bool alert = false, string? message = null, string? url = null, CancellationToken ct = default)
    {
        var req = new MessagesSetBotCallbackAnswerFunc
        {
            QueryId = queryId,
            CacheTime = cacheTime,
            Alert = alert,
            Message = message,
            Url = url,
        };
        return _client.CallAsync(req, ct);
    }
}
