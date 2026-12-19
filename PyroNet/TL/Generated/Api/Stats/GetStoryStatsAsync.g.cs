using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StatsApi
{
    public Task<IStatsStoryStats> GetStoryStatsAsync(IInputPeer peer, int id, bool dark = false, CancellationToken ct = default)
    {
        var req = new StatsGetStoryStatsFunc
        {
            Peer = peer,
            Id = id,
            Dark = dark,
        };
        return _client.CallAsync(req, ct);
    }
}
