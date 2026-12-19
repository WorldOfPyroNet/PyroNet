using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletNftItems> GetNftsAsync(string offset, int limit, CancellationToken ct = default)
    {
        var req = new WalletGetNftsFunc
        {
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
