using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReportReactionAsync(IInputPeer peer, int id, IInputPeer reactionPeer, CancellationToken ct = default)
    {
        var req = new MessagesReportReactionFunc
        {
            Peer = peer,
            Id = id,
            ReactionPeer = reactionPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
