using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<bool> TonConnectSubmitResponseAsync(long sessionId, int msgId, byte[] body, string? traceId = null, CancellationToken ct = default)
    {
        var req = new WalletTonConnectSubmitResponseFunc
        {
            SessionId = sessionId,
            MsgId = msgId,
            Body = body,
            TraceId = traceId,
        };
        return _client.CallAsync(req, ct);
    }
}
