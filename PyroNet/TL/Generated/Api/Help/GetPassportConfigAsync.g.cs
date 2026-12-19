using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpPassportConfig> GetPassportConfigAsync(int hash, CancellationToken ct = default)
    {
        var req = new HelpGetPassportConfigFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
