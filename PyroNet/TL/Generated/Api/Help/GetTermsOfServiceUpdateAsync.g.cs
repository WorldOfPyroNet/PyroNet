using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpTermsOfServiceUpdate> GetTermsOfServiceUpdateAsync(CancellationToken ct = default)
    {
        var req = new HelpGetTermsOfServiceUpdateFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
