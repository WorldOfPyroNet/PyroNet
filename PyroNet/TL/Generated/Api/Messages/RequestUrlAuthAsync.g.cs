using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUrlAuthResult> RequestUrlAuthAsync(IInputPeer? peer = null, int? msgId = null, int? buttonId = null, string? url = null, string? inAppOrigin = null, CancellationToken ct = default)
    {
        var req = new MessagesRequestUrlAuthFunc
        {
            Peer = peer,
            MsgId = msgId,
            ButtonId = buttonId,
            Url = url,
            InAppOrigin = inAppOrigin,
        };
        return _client.CallAsync(req, ct);
    }
}
