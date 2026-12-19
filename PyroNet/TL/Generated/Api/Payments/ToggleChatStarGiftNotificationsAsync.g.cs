using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> ToggleChatStarGiftNotificationsAsync(IInputPeer peer, bool enabled = false, CancellationToken ct = default)
    {
        var req = new PaymentsToggleChatStarGiftNotificationsFunc
        {
            Peer = peer,
            Enabled = enabled,
        };
        return _client.CallAsync(req, ct);
    }
}
