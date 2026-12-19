using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletTransactions> GetTransactionsByIDsAsync(List<string> id, CancellationToken ct = default)
    {
        var req = new WalletGetTransactionsByIDsFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
