using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> DiscardCallAsync(IInputPhoneCall peer, int duration, IPhoneCallDiscardReason reason, long connectionId, bool video = false, CancellationToken ct = default)
    {
        var req = new PhoneDiscardCallFunc
        {
            Peer = peer,
            Duration = duration,
            Reason = reason,
            ConnectionId = connectionId,
            Video = video,
        };
        return _client.CallAsync(req, ct);
    }
}
