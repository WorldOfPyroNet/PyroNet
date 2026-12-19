using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletStakingPrepared> StakeAsync(long amount, bool stakeAll = false, CancellationToken ct = default)
    {
        var req = new WalletStakeFunc
        {
            Amount = amount,
            StakeAll = stakeAll,
        };
        return _client.CallAsync(req, ct);
    }
}
