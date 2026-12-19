using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> LaunchPrepaidGiveawayAsync(IInputPeer peer, long giveawayId, IInputStorePaymentPurpose purpose, CancellationToken ct = default)
    {
        var req = new PaymentsLaunchPrepaidGiveawayFunc
        {
            Peer = peer,
            GiveawayId = giveawayId,
            Purpose = purpose,
        };
        return _client.CallAsync(req, ct);
    }
}
