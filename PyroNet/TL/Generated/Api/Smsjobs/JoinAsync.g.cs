using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class SmsjobsApi
{
    public Task<bool> JoinAsync(CancellationToken ct = default)
    {
        var req = new SmsjobsJoinFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
