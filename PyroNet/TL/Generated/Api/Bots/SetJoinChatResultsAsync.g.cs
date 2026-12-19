using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> SetJoinChatResultsAsync(long queryId, IJoinChatBotResult result, CancellationToken ct = default)
    {
        var req = new BotsSetJoinChatResultsFunc
        {
            QueryId = queryId,
            Result = result,
        };
        return _client.CallAsync(req, ct);
    }
}
