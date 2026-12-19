using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> WithdrawStarGiftAsync(IInputSavedStarGift stargift, byte[] tmpPassword, bool keepOnProfile = false, CancellationToken ct = default)
    {
        var req = new PaymentsWithdrawStarGiftFunc
        {
            Stargift = stargift,
            TmpPassword = tmpPassword,
            KeepOnProfile = keepOnProfile,
        };
        return _client.CallAsync(req, ct);
    }
}
