using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> FulfillStarsSubscriptionAsync(IInputPeer peer, string subscriptionId, CancellationToken ct = default)
    {
        var req = new PaymentsFulfillStarsSubscriptionFunc
        {
            Peer = peer,
            SubscriptionId = subscriptionId,
        };
        return _client.CallAsync(req, ct);
    }
}
