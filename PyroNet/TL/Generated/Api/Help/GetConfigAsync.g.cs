using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IConfig> GetConfigAsync(CancellationToken ct = default)
    {
        var req = new HelpGetConfigFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
