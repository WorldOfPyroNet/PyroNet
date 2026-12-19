using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletTransactions> GetTransactionsByMsgHashAsync(List<string> msgHash, CancellationToken ct = default)
    {
        var req = new WalletGetTransactionsByMsgHashFunc
        {
            MsgHash = msgHash,
        };
        return _client.CallAsync(req, ct);
    }
}
