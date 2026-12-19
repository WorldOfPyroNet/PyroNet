using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsGiveawayInfo> GetGiveawayInfoAsync(IInputPeer peer, int msgId, CancellationToken ct = default)
    {
        var req = new PaymentsGetGiveawayInfoFunc
        {
            Peer = peer,
            MsgId = msgId,
        };
        return _client.CallAsync(req, ct);
    }
}
