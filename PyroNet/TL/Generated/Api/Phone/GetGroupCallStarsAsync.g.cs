using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhoneGroupCallStars> GetGroupCallStarsAsync(IInputGroupCall call, CancellationToken ct = default)
    {
        var req = new PhoneGetGroupCallStarsFunc
        {
            Call = call,
        };
        return _client.CallAsync(req, ct);
    }
}
