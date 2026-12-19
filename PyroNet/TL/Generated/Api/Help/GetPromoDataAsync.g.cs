using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpPromoData> GetPromoDataAsync(CancellationToken ct = default)
    {
        var req = new HelpGetPromoDataFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
