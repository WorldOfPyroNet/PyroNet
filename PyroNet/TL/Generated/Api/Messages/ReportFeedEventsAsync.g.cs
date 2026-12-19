using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReportFeedEventsAsync(List<IInputFeedEvent> events, CancellationToken ct = default)
    {
        var req = new MessagesReportFeedEventsFunc
        {
            Events = events,
        };
        return _client.CallAsync(req, ct);
    }
}
