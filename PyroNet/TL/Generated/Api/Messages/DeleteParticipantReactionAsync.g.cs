using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> DeleteParticipantReactionAsync(IInputPeer peer, int msgId, IInputPeer participant, CancellationToken ct = default)
    {
        var req = new MessagesDeleteParticipantReactionFunc
        {
            Peer = peer,
            MsgId = msgId,
            Participant = participant,
        };
        return _client.CallAsync(req, ct);
    }
}
