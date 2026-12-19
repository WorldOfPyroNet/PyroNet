using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> DiscardGroupCallAsync(IInputGroupCall call, CancellationToken ct = default)
    {
        var req = new PhoneDiscardGroupCallFunc
        {
            Call = call,
        };
        return _client.CallAsync(req, ct);
    }
}
