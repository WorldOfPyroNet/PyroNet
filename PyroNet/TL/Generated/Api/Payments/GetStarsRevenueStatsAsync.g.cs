using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarsRevenueStats> GetStarsRevenueStatsAsync(IInputPeer peer, bool dark = false, bool ton = false, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsRevenueStatsFunc
        {
            Peer = peer,
            Dark = dark,
            Ton = ton,
        };
        return _client.CallAsync(req, ct);
    }
}
