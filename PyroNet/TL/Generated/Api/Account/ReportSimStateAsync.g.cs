using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> ReportSimStateAsync(bool simPresent = false, bool simChanged = false, IInputSimInfo? sim = null, CancellationToken ct = default)
    {
        var req = new AccountReportSimStateFunc
        {
            SimPresent = simPresent,
            SimChanged = simChanged,
            Sim = sim,
        };
        return _client.CallAsync(req, ct);
    }
}
