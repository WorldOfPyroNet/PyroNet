using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> AnswerWebhookJSONQueryAsync(long queryId, IDataJSON data, CancellationToken ct = default)
    {
        var req = new BotsAnswerWebhookJSONQueryFunc
        {
            QueryId = queryId,
            Data = data,
        };
        return _client.CallAsync(req, ct);
    }
}
