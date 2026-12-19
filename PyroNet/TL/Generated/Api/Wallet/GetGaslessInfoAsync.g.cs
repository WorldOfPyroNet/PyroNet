using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IUpdates> GetGaslessInfoAsync(CancellationToken ct = default)
    {
        var req = new WalletGetGaslessInfoFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
