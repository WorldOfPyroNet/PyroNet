using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class SmsjobsApi
{
    public Task<ISmsjobsEligibilityToJoin> IsEligibleToJoinAsync(CancellationToken ct = default)
    {
        var req = new SmsjobsIsEligibleToJoinFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
