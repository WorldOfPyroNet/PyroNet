using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetDefaultHistoryTTLAsync(int period, CancellationToken ct = default)
    {
        var req = new MessagesSetDefaultHistoryTTLFunc
        {
            Period = period,
        };
        return _client.CallAsync(req, ct);
    }
}
