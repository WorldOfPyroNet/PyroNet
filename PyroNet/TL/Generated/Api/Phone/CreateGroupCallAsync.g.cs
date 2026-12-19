using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> CreateGroupCallAsync(IInputPeer peer, int randomId, bool rtmpStream = false, string? title = null, int? scheduleDate = null, CancellationToken ct = default)
    {
        var req = new PhoneCreateGroupCallFunc
        {
            Peer = peer,
            RandomId = randomId,
            RtmpStream = rtmpStream,
            Title = title,
            ScheduleDate = scheduleDate,
        };
        return _client.CallAsync(req, ct);
    }
}
