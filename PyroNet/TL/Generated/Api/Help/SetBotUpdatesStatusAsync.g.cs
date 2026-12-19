using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<bool> SetBotUpdatesStatusAsync(int pendingUpdatesCount, string message, CancellationToken ct = default)
    {
        var req = new HelpSetBotUpdatesStatusFunc
        {
            PendingUpdatesCount = pendingUpdatesCount,
            Message = message,
        };
        return _client.CallAsync(req, ct);
    }
}
