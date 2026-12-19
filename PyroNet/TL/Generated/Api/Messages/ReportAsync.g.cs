using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IReportResult> ReportAsync(IInputPeer peer, List<int> id, byte[] option, string message, CancellationToken ct = default)
    {
        var req = new MessagesReportFunc
        {
            Peer = peer,
            Id = id,
            Option = option,
            Message = message,
        };
        return _client.CallAsync(req, ct);
    }
}
