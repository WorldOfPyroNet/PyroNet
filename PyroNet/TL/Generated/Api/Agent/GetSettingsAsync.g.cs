using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AgentApi
{
    public Task<IAgentSettings> GetSettingsAsync(CancellationToken ct = default)
    {
        var req = new AgentGetSettingsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
