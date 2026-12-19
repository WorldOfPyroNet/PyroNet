using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<INearestDc> GetNearestDcAsync(CancellationToken ct = default)
    {
        var req = new HelpGetNearestDcFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
