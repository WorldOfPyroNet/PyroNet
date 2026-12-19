using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarGiftWithdrawalUrl> GetStarGiftWithdrawalUrlAsync(IInputSavedStarGift stargift, byte[] tmpPassword, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarGiftWithdrawalUrlFunc
        {
            Stargift = stargift,
            TmpPassword = tmpPassword,
        };
        return _client.CallAsync(req, ct);
    }
}
