using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StatsApi
{
    public Task<IStatsMegagroupStats> GetMegagroupStatsAsync(IInputChannel channel, bool dark = false, CancellationToken ct = default)
    {
        var req = new StatsGetMegagroupStatsFunc
        {
            Channel = channel,
            Dark = dark,
        };
        return _client.CallAsync(req, ct);
    }
}
