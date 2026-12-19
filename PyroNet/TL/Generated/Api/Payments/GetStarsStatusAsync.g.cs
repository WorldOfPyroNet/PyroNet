using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarsStatus> GetStarsStatusAsync(IInputPeer peer, bool ton = false, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsStatusFunc
        {
            Peer = peer,
            Ton = ton,
        };
        return _client.CallAsync(req, ct);
    }
}
