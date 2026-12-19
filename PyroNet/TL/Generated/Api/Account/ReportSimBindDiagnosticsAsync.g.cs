using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUpdates> ReportSimBindDiagnosticsAsync(List<IInputSimBindDiagnosticEvent> events, CancellationToken ct = default)
    {
        var req = new AccountReportSimBindDiagnosticsFunc
        {
            Events = events,
        };
        return _client.CallAsync(req, ct);
    }
}
