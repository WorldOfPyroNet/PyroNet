using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhoneGroupCallStreamRtmpUrl> GetGroupCallStreamRtmpUrlAsync(IInputPeer peer, bool revoke, bool liveStory = false, CancellationToken ct = default)
    {
        var req = new PhoneGetGroupCallStreamRtmpUrlFunc
        {
            Peer = peer,
            Revoke = revoke,
            LiveStory = liveStory,
        };
        return _client.CallAsync(req, ct);
    }
}
