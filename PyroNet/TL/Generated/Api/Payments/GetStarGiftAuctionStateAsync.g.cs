using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftAuctionState> GetStarGiftAuctionStateAsync(IInputStarGiftAuction auction, int version, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarGiftAuctionStateFunc
        {
            Auction = auction,
            Version = version,
        };
        return _client.CallAsync(req, ct);
    }
}
