using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhoneGroupCallStreamChannels> GetGroupCallStreamChannelsAsync(IInputGroupCall call, CancellationToken ct = default)
    {
        var req = new PhoneGetGroupCallStreamChannelsFunc
        {
            Call = call,
        };
        return _client.CallAsync(req, ct);
    }
}
