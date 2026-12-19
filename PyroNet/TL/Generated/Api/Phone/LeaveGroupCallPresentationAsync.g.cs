using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> LeaveGroupCallPresentationAsync(IInputGroupCall call, CancellationToken ct = default)
    {
        var req = new PhoneLeaveGroupCallPresentationFunc
        {
            Call = call,
        };
        return _client.CallAsync(req, ct);
    }
}
