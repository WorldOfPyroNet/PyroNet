using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> StartScheduledGroupCallAsync(IInputGroupCall call, CancellationToken ct = default)
    {
        var req = new PhoneStartScheduledGroupCallFunc
        {
            Call = call,
        };
        return _client.CallAsync(req, ct);
    }
}
