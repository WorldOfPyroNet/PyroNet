using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class CommunitiesApi
{
    public Task<ICommunitiesParticipantJoinedChats> GetParticipantJoinedChatsAsync(IInputChannel community, IInputPeer participant, CancellationToken ct = default)
    {
        var req = new CommunitiesGetParticipantJoinedChatsFunc
        {
            Community = community,
            Participant = participant,
        };
        return _client.CallAsync(req, ct);
    }
}
