using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpPeerColors> GetPeerProfileColorsAsync(int hash, CancellationToken ct = default)
    {
        var req = new HelpGetPeerProfileColorsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
