using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhoneGroupCall> GetGroupCallAsync(IInputGroupCall call, int limit, CancellationToken ct = default)
    {
        var req = new PhoneGetGroupCallFunc
        {
            Call = call,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
