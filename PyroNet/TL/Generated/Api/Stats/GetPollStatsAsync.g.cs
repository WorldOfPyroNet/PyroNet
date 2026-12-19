using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StatsApi
{
    public Task<IStatsPollStats> GetPollStatsAsync(IInputPeer peer, int msgId, bool dark = false, CancellationToken ct = default)
    {
        var req = new StatsGetPollStatsFunc
        {
            Peer = peer,
            MsgId = msgId,
            Dark = dark,
        };
        return _client.CallAsync(req, ct);
    }
}
