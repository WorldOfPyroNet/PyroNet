using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftDepositPayload> DepositStarGiftAsync(IInputPeer peer, string slug, bool hideSender = false, CancellationToken ct = default)
    {
        var req = new PaymentsDepositStarGiftFunc
        {
            Peer = peer,
            Slug = slug,
            HideSender = hideSender,
        };
        return _client.CallAsync(req, ct);
    }
}
