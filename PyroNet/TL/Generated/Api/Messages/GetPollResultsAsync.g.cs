using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> GetPollResultsAsync(IInputPeer peer, int msgId, long pollHash, CancellationToken ct = default)
    {
        var req = new MessagesGetPollResultsFunc
        {
            Peer = peer,
            MsgId = msgId,
            PollHash = pollHash,
        };
        return _client.CallAsync(req, ct);
    }
}
