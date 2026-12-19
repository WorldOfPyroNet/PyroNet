using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class SmsjobsApi
{
    public Task<ISmsjobsStatus> GetStatusAsync(CancellationToken ct = default)
    {
        var req = new SmsjobsGetStatusFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
