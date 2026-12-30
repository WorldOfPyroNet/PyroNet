using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AgentApi
{
    public Task<IAgentSettings> SetEffortAsync(string effort, CancellationToken ct = default)
    {
        var req = new AgentSetEffortFunc
        {
            Effort = effort,
        };
        return _client.CallAsync(req, ct);
    }
}
