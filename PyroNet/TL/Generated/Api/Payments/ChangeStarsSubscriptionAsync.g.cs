using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> ChangeStarsSubscriptionAsync(IInputPeer peer, string subscriptionId, bool? canceled = null, CancellationToken ct = default)
    {
        var req = new PaymentsChangeStarsSubscriptionFunc
        {
            Peer = peer,
            SubscriptionId = subscriptionId,
            Canceled = canceled,
        };
        return _client.CallAsync(req, ct);
    }
}
