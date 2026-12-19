using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IUpdates> SendStarGiftOfferAsync(IInputPeer peer, string slug, IStarsAmount price, int duration, long randomId, long? allowPaidStars = null, CancellationToken ct = default)
    {
        var req = new PaymentsSendStarGiftOfferFunc
        {
            Peer = peer,
            Slug = slug,
            Price = price,
            Duration = duration,
            RandomId = randomId,
            AllowPaidStars = allowPaidStars,
        };
        return _client.CallAsync(req, ct);
    }
}
