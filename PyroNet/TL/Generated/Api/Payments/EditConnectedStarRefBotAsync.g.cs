using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsConnectedStarRefBots> EditConnectedStarRefBotAsync(IInputPeer peer, string link, bool revoked = false, CancellationToken ct = default)
    {
        var req = new PaymentsEditConnectedStarRefBotFunc
        {
            Peer = peer,
            Link = link,
            Revoked = revoked,
        };
        return _client.CallAsync(req, ct);
    }
}
