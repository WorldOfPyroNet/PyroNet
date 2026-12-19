using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarsStatus> GetStarsTransactionsByIDAsync(IInputPeer peer, List<IInputStarsTransaction> id, bool ton = false, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsTransactionsByIDFunc
        {
            Peer = peer,
            Id = id,
            Ton = ton,
        };
        return _client.CallAsync(req, ct);
    }
}
