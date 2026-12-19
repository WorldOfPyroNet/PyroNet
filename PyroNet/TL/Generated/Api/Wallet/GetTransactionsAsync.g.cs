using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletTransactions> GetTransactionsAsync(string offset, int limit, bool inbound = false, bool outbound = false, CancellationToken ct = default)
    {
        var req = new WalletGetTransactionsFunc
        {
            Offset = offset,
            Limit = limit,
            Inbound = inbound,
            Outbound = outbound,
        };
        return _client.CallAsync(req, ct);
    }
}
