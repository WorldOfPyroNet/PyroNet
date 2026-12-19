using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpPeerColors> GetPeerColorsAsync(int hash, CancellationToken ct = default)
    {
        var req = new HelpGetPeerColorsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
