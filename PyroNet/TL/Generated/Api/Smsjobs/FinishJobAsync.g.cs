using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class SmsjobsApi
{
    public Task<bool> FinishJobAsync(string jobId, string? error = null, CancellationToken ct = default)
    {
        var req = new SmsjobsFinishJobFunc
        {
            JobId = jobId,
            Error = error,
        };
        return _client.CallAsync(req, ct);
    }
}
