using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> DeleteGroupCallParticipantMessagesAsync(IInputGroupCall call, IInputPeer participant, bool reportSpam = false, CancellationToken ct = default)
    {
        var req = new PhoneDeleteGroupCallParticipantMessagesFunc
        {
            Call = call,
            Participant = participant,
            ReportSpam = reportSpam,
        };
        return _client.CallAsync(req, ct);
    }
}
