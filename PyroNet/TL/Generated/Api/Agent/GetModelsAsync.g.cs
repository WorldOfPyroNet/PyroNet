using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AgentApi
{
    public Task<IAgentModels> GetModelsAsync(string provider, int limit, string? query = null, string? offset = null, CancellationToken ct = default)
    {
        var req = new AgentGetModelsFunc
        {
            Provider = provider,
            Limit = limit,
            Query = query,
            Offset = offset,
        };
        return _client.CallAsync(req, ct);
    }
}
