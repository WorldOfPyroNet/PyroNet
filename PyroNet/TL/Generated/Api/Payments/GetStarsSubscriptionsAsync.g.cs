using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarsStatus> GetStarsSubscriptionsAsync(IInputPeer peer, string offset, bool missingBalance = false, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsSubscriptionsFunc
        {
            Peer = peer,
            Offset = offset,
            MissingBalance = missingBalance,
        };
        return _client.CallAsync(req, ct);
    }
}
