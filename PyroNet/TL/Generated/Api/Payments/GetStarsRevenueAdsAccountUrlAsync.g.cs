using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarsRevenueAdsAccountUrl> GetStarsRevenueAdsAccountUrlAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsRevenueAdsAccountUrlFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
