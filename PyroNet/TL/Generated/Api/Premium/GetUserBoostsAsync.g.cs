using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PremiumApi
{
    public Task<IPremiumBoostsList> GetUserBoostsAsync(IInputPeer peer, IInputUser userId, CancellationToken ct = default)
    {
        var req = new PremiumGetUserBoostsFunc
        {
            Peer = peer,
            UserId = userId,
        };
        return _client.CallAsync(req, ct);
    }
}
