using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> DeleteParticipantReactionsAsync(IInputPeer peer, IInputPeer participant, CancellationToken ct = default)
    {
        var req = new MessagesDeleteParticipantReactionsFunc
        {
            Peer = peer,
            Participant = participant,
        };
        return _client.CallAsync(req, ct);
    }
}
