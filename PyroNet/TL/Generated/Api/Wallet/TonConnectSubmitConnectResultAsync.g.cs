using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<bool> TonConnectSubmitConnectResultAsync(long sessionId, byte[] challengeAnswer, byte[] body, bool error = false, string? traceId = null, CancellationToken ct = default)
    {
        var req = new WalletTonConnectSubmitConnectResultFunc
        {
            SessionId = sessionId,
            ChallengeAnswer = challengeAnswer,
            Body = body,
            Error = error,
            TraceId = traceId,
        };
        return _client.CallAsync(req, ct);
    }
}
