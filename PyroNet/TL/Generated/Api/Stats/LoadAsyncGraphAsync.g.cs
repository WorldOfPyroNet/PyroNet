using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StatsApi
{
    public Task<IStatsGraph> LoadAsyncGraphAsync(string token, long? x = null, CancellationToken ct = default)
    {
        var req = new StatsLoadAsyncGraphFunc
        {
            Token = token,
            X = x,
        };
        return _client.CallAsync(req, ct);
    }
}
