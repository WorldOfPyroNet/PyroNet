using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> EditChatParticipantRankAsync(IInputPeer peer, IInputPeer participant, string rank, CancellationToken ct = default)
    {
        var req = new MessagesEditChatParticipantRankFunc
        {
            Peer = peer,
            Participant = participant,
            Rank = rank,
        };
        return _client.CallAsync(req, ct);
    }
}
