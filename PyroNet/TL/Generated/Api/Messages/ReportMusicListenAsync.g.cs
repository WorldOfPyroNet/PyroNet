using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReportMusicListenAsync(IInputDocument id, int listenedDuration, CancellationToken ct = default)
    {
        var req = new MessagesReportMusicListenFunc
        {
            Id = id,
            ListenedDuration = listenedDuration,
        };
        return _client.CallAsync(req, ct);
    }
}
