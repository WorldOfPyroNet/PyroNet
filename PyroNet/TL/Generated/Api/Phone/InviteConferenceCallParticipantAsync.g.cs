using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> InviteConferenceCallParticipantAsync(IInputGroupCall call, IInputUser userId, bool video = false, CancellationToken ct = default)
    {
        var req = new PhoneInviteConferenceCallParticipantFunc
        {
            Call = call,
            UserId = userId,
            Video = video,
        };
        return _client.CallAsync(req, ct);
    }
}
