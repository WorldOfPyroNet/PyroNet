using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGifts> GetStarGiftsAsync(int hash, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarGiftsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
