using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletExistingBalance> GetExistingWaltBalanceAsync(CancellationToken ct = default)
    {
        var req = new WalletGetExistingWaltBalanceFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
