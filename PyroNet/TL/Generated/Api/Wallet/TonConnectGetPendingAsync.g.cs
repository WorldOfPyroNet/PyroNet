using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletTonConnectPending> TonConnectGetPendingAsync(string? dappClientId = null, long? sessionId = null, CancellationToken ct = default)
    {
        var req = new WalletTonConnectGetPendingFunc
        {
            DappClientId = dappClientId,
            SessionId = sessionId,
        };
        return _client.CallAsync(req, ct);
    }
}
