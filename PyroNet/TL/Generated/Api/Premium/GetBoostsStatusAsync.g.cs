using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PremiumApi
{
    public Task<IPremiumBoostsStatus> GetBoostsStatusAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new PremiumGetBoostsStatusFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
