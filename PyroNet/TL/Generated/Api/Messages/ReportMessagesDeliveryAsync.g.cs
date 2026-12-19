using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReportMessagesDeliveryAsync(IInputPeer peer, List<int> id, bool push = false, CancellationToken ct = default)
    {
        var req = new MessagesReportMessagesDeliveryFunc
        {
            Peer = peer,
            Id = id,
            Push = push,
        };
        return _client.CallAsync(req, ct);
    }
}
