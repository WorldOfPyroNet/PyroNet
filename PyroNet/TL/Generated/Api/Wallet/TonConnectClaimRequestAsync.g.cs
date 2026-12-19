using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<bool> TonConnectClaimRequestAsync(long sessionId, int msgId, string appRequestId, bool declined = false, byte[]? challengeAnswer = null, CancellationToken ct = default)
    {
        var req = new WalletTonConnectClaimRequestFunc
        {
            SessionId = sessionId,
            MsgId = msgId,
            AppRequestId = appRequestId,
            Declined = declined,
            ChallengeAnswer = challengeAnswer,
        };
        return _client.CallAsync(req, ct);
    }
}
