using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class SmsjobsApi
{
    public Task<ISmsJob> GetSmsJobAsync(string jobId, CancellationToken ct = default)
    {
        var req = new SmsjobsGetSmsJobFunc
        {
            JobId = jobId,
        };
        return _client.CallAsync(req, ct);
    }
}
