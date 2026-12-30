using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AgentApi
{
    public Task<IAgentProviders> GetProvidersAsync(long hash, CancellationToken ct = default)
    {
        var req = new AgentGetProvidersFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
