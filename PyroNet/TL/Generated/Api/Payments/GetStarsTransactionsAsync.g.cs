using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarsStatus> GetStarsTransactionsAsync(IInputPeer peer, string offset, int limit, bool inbound = false, bool outbound = false, bool ascending = false, bool ton = false, string? subscriptionId = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsTransactionsFunc
        {
            Peer = peer,
            Offset = offset,
            Limit = limit,
            Inbound = inbound,
            Outbound = outbound,
            Ascending = ascending,
            Ton = ton,
            SubscriptionId = subscriptionId,
        };
        return _client.CallAsync(req, ct);
    }
}
