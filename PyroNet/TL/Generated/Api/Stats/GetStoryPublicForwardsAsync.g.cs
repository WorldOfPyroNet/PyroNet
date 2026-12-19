using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StatsApi
{
    public Task<IStatsPublicForwards> GetStoryPublicForwardsAsync(IInputPeer peer, int id, string offset, int limit, CancellationToken ct = default)
    {
        var req = new StatsGetStoryPublicForwardsFunc
        {
            Peer = peer,
            Id = id,
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
