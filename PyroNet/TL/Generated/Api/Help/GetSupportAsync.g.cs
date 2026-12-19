using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpSupport> GetSupportAsync(CancellationToken ct = default)
    {
        var req = new HelpGetSupportFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
