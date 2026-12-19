using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpSupportName> GetSupportNameAsync(CancellationToken ct = default)
    {
        var req = new HelpGetSupportNameFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
