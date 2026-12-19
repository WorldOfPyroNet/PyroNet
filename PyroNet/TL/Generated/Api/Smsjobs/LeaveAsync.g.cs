using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class SmsjobsApi
{
    public Task<bool> LeaveAsync(CancellationToken ct = default)
    {
        var req = new SmsjobsLeaveFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
