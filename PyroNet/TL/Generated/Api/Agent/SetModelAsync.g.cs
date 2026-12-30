using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AgentApi
{
    public Task<IAgentSettings> SetModelAsync(string model, CancellationToken ct = default)
    {
        var req = new AgentSetModelFunc
        {
            Model = model,
        };
        return _client.CallAsync(req, ct);
    }
}
