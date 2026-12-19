using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<List<int>> CheckGroupCallAsync(IInputGroupCall call, List<int> sources, CancellationToken ct = default)
    {
        var req = new PhoneCheckGroupCallFunc
        {
            Call = call,
            Sources = sources,
        };
        return _client.CallAsync(req, ct);
    }
}
