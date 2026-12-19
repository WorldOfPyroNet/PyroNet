using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletStakingInfo> GetStakingInfoAsync(CancellationToken ct = default)
    {
        var req = new WalletGetStakingInfoFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
