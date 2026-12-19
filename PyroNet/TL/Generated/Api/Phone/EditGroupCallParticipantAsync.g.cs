using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> EditGroupCallParticipantAsync(IInputGroupCall call, IInputPeer participant, bool? muted = null, int? volume = null, bool? raiseHand = null, bool? videoStopped = null, bool? videoPaused = null, bool? presentationPaused = null, CancellationToken ct = default)
    {
        var req = new PhoneEditGroupCallParticipantFunc
        {
            Call = call,
            Participant = participant,
            Muted = muted,
            Volume = volume,
            RaiseHand = raiseHand,
            VideoStopped = videoStopped,
            VideoPaused = videoPaused,
            PresentationPaused = presentationPaused,
        };
        return _client.CallAsync(req, ct);
    }
}
