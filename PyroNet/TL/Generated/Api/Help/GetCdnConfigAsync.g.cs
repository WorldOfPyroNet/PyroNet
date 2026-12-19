using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<ICdnConfig> GetCdnConfigAsync(CancellationToken ct = default)
    {
        var req = new HelpGetCdnConfigFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
