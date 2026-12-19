using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StatsApi
{
    public Task<IStatsMessageStats> GetMessageStatsAsync(IInputChannel channel, int msgId, bool dark = false, CancellationToken ct = default)
    {
        var req = new StatsGetMessageStatsFunc
        {
            Channel = channel,
            MsgId = msgId,
            Dark = dark,
        };
        return _client.CallAsync(req, ct);
    }
}
