using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReportNotSpamAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new MessagesReportNotSpamFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
