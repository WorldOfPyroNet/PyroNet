using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<bool> SaveAppLogAsync(List<IInputAppEvent> events, CancellationToken ct = default)
    {
        var req = new HelpSaveAppLogFunc
        {
            Events = events,
        };
        return _client.CallAsync(req, ct);
    }
}
