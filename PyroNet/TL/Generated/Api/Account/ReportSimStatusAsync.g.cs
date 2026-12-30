using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> ReportSimStatusAsync(IInputSimStatus status, CancellationToken ct = default)
    {
        var req = new AccountReportSimStatusFunc
        {
            Status = status,
        };
        return _client.CallAsync(req, ct);
    }
}
