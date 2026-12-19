using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> SendConferenceCallBroadcastAsync(IInputGroupCall call, byte[] block, CancellationToken ct = default)
    {
        var req = new PhoneSendConferenceCallBroadcastFunc
        {
            Call = call,
            Block = block,
        };
        return _client.CallAsync(req, ct);
    }
}
