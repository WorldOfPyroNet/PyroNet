using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftActiveAuctions> GetStarGiftActiveAuctionsAsync(long hash, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarGiftActiveAuctionsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
