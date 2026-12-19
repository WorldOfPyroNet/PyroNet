using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class EphemeralApi
{
    public Task<IReportResult> ReportMessageAsync(IInputPeer peer, int id, byte[] option, string message, CancellationToken ct = default)
    {
        var req = new EphemeralReportMessageFunc
        {
            Peer = peer,
            Id = id,
            Option = option,
            Message = message,
        };
        return _client.CallAsync(req, ct);
    }
}
