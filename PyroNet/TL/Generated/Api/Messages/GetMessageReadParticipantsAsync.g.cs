using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IReadParticipantDate>> GetMessageReadParticipantsAsync(IInputPeer peer, int msgId, CancellationToken ct = default)
    {
        var req = new MessagesGetMessageReadParticipantsFunc
        {
            Peer = peer,
            MsgId = msgId,
        };
        return _client.CallAsync(req, ct);
    }
}
