using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AgentApi
{
    public Task<IAgentSettings> SetActiveProviderAsync(string provider, CancellationToken ct = default)
    {
        var req = new AgentSetActiveProviderFunc
        {
            Provider = provider,
        };
        return _client.CallAsync(req, ct);
    }
}
