using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StatsApi
{
    public Task<IStatsPublicForwards> GetMessagePublicForwardsAsync(IInputChannel channel, int msgId, string offset, int limit, CancellationToken ct = default)
    {
        var req = new StatsGetMessagePublicForwardsFunc
        {
            Channel = channel,
            MsgId = msgId,
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
