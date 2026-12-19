using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<ITonConnectNextEventId> TonConnectNextEventIdAsync(long sessionId, CancellationToken ct = default)
    {
        var req = new WalletTonConnectNextEventIdFunc
        {
            SessionId = sessionId,
        };
        return _client.CallAsync(req, ct);
    }
}
