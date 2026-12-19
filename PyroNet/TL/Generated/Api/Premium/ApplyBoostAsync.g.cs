using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PremiumApi
{
    public Task<IPremiumMyBoosts> ApplyBoostAsync(IInputPeer peer, List<int>? slots = null, CancellationToken ct = default)
    {
        var req = new PremiumApplyBoostFunc
        {
            Peer = peer,
            Slots = slots,
        };
        return _client.CallAsync(req, ct);
    }
}
