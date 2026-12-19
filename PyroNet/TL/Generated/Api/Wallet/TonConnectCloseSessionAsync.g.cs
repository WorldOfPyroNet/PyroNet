using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<bool> TonConnectCloseSessionAsync(long sessionId, byte[]? body = null, CancellationToken ct = default)
    {
        var req = new WalletTonConnectCloseSessionFunc
        {
            SessionId = sessionId,
            Body = body,
        };
        return _client.CallAsync(req, ct);
    }
}
