using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReportSpamAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new MessagesReportSpamFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
