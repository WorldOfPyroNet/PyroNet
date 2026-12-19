using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StatsApi
{
    public Task<IStatsBroadcastStats> GetBroadcastStatsAsync(IInputChannel channel, bool dark = false, CancellationToken ct = default)
    {
        var req = new StatsGetBroadcastStatsFunc
        {
            Channel = channel,
            Dark = dark,
        };
        return _client.CallAsync(req, ct);
    }
}
