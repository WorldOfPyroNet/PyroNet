using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ReportPeerAsync(IInputPeer peer, IReportReason reason, string message, CancellationToken ct = default)
    {
        var req = new AccountReportPeerFunc
        {
            Peer = peer,
            Reason = reason,
            Message = message,
        };
        return _client.CallAsync(req, ct);
    }
}
