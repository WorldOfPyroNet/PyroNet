using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletStakingPrepared> UnstakeAsync(long amount, bool withdrawAll = false, CancellationToken ct = default)
    {
        var req = new WalletUnstakeFunc
        {
            Amount = amount,
            WithdrawAll = withdrawAll,
        };
        return _client.CallAsync(req, ct);
    }
}
