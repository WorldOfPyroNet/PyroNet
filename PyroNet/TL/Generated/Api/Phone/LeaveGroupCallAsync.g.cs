using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> LeaveGroupCallAsync(IInputGroupCall call, int source, CancellationToken ct = default)
    {
        var req = new PhoneLeaveGroupCallFunc
        {
            Call = call,
            Source = source,
        };
        return _client.CallAsync(req, ct);
    }
}
