using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletTonConnectSessions> TonConnectGetSessionsAsync(CancellationToken ct = default)
    {
        var req = new WalletTonConnectGetSessionsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
