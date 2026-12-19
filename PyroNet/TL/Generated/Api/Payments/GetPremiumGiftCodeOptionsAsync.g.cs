using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<List<IPremiumGiftCodeOption>> GetPremiumGiftCodeOptionsAsync(IInputPeer? boostPeer = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetPremiumGiftCodeOptionsFunc
        {
            BoostPeer = boostPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
