using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class CommunitiesApi
{
    public Task<bool> ToggleParticipantBannedAsync(IInputChannel community, IInputPeer participant, bool unban = false, CancellationToken ct = default)
    {
        var req = new CommunitiesToggleParticipantBannedFunc
        {
            Community = community,
            Participant = participant,
            Unban = unban,
        };
        return _client.CallAsync(req, ct);
    }
}
