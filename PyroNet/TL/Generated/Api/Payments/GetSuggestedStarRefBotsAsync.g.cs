using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsSuggestedStarRefBots> GetSuggestedStarRefBotsAsync(IInputPeer peer, string offset, int limit, bool orderByRevenue = false, bool orderByDate = false, CancellationToken ct = default)
    {
        var req = new PaymentsGetSuggestedStarRefBotsFunc
        {
            Peer = peer,
            Offset = offset,
            Limit = limit,
            OrderByRevenue = orderByRevenue,
            OrderByDate = orderByDate,
        };
        return _client.CallAsync(req, ct);
    }
}
