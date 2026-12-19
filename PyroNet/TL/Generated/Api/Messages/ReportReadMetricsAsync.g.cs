using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReportReadMetricsAsync(IInputPeer peer, List<IInputMessageReadMetric> metrics, CancellationToken ct = default)
    {
        var req = new MessagesReportReadMetricsFunc
        {
            Peer = peer,
            Metrics = metrics,
        };
        return _client.CallAsync(req, ct);
    }
}
