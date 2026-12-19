using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetBotPrecheckoutResultsAsync(long queryId, bool success = false, string? error = null, CancellationToken ct = default)
    {
        var req = new MessagesSetBotPrecheckoutResultsFunc
        {
            QueryId = queryId,
            Success = success,
            Error = error,
        };
        return _client.CallAsync(req, ct);
    }
}
