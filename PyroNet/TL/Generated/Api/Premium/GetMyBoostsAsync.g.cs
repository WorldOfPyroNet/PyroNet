using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PremiumApi
{
    public Task<IPremiumMyBoosts> GetMyBoostsAsync(CancellationToken ct = default)
    {
        var req = new PremiumGetMyBoostsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
