using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PremiumApi
{
    public Task<IPremiumBoostsList> GetBoostsListAsync(IInputPeer peer, string offset, int limit, bool gifts = false, CancellationToken ct = default)
    {
        var req = new PremiumGetBoostsListFunc
        {
            Peer = peer,
            Offset = offset,
            Limit = limit,
            Gifts = gifts,
        };
        return _client.CallAsync(req, ct);
    }
}
