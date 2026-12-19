using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IDefaultHistoryTTL> GetDefaultHistoryTTLAsync(CancellationToken ct = default)
    {
        var req = new MessagesGetDefaultHistoryTTLFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
