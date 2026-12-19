using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpPremiumPromo> GetPremiumPromoAsync(CancellationToken ct = default)
    {
        var req = new HelpGetPremiumPromoFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
