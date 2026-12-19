using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> ToggleGroupCallStartSubscriptionAsync(IInputGroupCall call, bool subscribed, CancellationToken ct = default)
    {
        var req = new PhoneToggleGroupCallStartSubscriptionFunc
        {
            Call = call,
            Subscribed = subscribed,
        };
        return _client.CallAsync(req, ct);
    }
}
