using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AgentApi
{
    public Task<IAgentSettings> ConnectAsync(string provider, string key, CancellationToken ct = default)
    {
        var req = new AgentConnectFunc
        {
            Provider = provider,
            Key = key,
        };
        return _client.CallAsync(req, ct);
    }
}
