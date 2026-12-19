using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftOnchainSalePayload> BuyStarGiftOnchainAsync(string slug, long expectedAmount, bool showName = false, IInputPeer? peer = null, ITextWithEntities? message = null, CancellationToken ct = default)
    {
        var req = new PaymentsBuyStarGiftOnchainFunc
        {
            Slug = slug,
            ExpectedAmount = expectedAmount,
            ShowName = showName,
            Peer = peer,
            Message = message,
        };
        return _client.CallAsync(req, ct);
    }
}
