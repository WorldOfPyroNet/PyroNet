using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> EditGroupCallTitleAsync(IInputGroupCall call, string title, CancellationToken ct = default)
    {
        var req = new PhoneEditGroupCallTitleFunc
        {
            Call = call,
            Title = title,
        };
        return _client.CallAsync(req, ct);
    }
}
