using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetBotWidgetQueryAnswerAsync(long queryId, string? result = null, CancellationToken ct = default)
    {
        var req = new MessagesSetBotWidgetQueryAnswerFunc
        {
            QueryId = queryId,
            Result = result,
        };
        return _client.CallAsync(req, ct);
    }
}
