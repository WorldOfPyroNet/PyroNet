using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AgentApi
{
    public Task<IAgentSettings> DisconnectAsync(string provider, CancellationToken ct = default)
    {
        var req = new AgentDisconnectFunc
        {
            Provider = provider,
        };
        return _client.CallAsync(req, ct);
    }
}
