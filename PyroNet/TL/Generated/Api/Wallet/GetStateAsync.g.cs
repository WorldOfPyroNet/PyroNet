using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletState> GetStateAsync(CancellationToken ct = default)
    {
        var req = new WalletGetStateFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
