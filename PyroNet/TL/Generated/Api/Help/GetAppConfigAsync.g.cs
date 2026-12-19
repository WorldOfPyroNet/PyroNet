using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpAppConfig> GetAppConfigAsync(int hash, CancellationToken ct = default)
    {
        var req = new HelpGetAppConfigFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
