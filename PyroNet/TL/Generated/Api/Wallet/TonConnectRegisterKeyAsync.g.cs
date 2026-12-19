using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletTonConnectChallenge> TonConnectRegisterKeyAsync(long sessionId, string clientId, CancellationToken ct = default)
    {
        var req = new WalletTonConnectRegisterKeyFunc
        {
            SessionId = sessionId,
            ClientId = clientId,
        };
        return _client.CallAsync(req, ct);
    }
}
