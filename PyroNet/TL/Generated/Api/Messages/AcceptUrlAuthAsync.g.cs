using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUrlAuthResult> AcceptUrlAuthAsync(bool writeAllowed = false, bool sharePhoneNumber = false, IInputPeer? peer = null, int? msgId = null, int? buttonId = null, string? url = null, string? matchCode = null, IInputTonConnectOauthSession? tonconnectSession = null, CancellationToken ct = default)
    {
        var req = new MessagesAcceptUrlAuthFunc
        {
            WriteAllowed = writeAllowed,
            SharePhoneNumber = sharePhoneNumber,
            Peer = peer,
            MsgId = msgId,
            ButtonId = buttonId,
            Url = url,
            MatchCode = matchCode,
            TonconnectSession = tonconnectSession,
        };
        return _client.CallAsync(req, ct);
    }
}
