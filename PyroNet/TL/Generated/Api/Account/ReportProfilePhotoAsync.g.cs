using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ReportProfilePhotoAsync(IInputPeer peer, IInputPhoto photoId, IReportReason reason, string message, CancellationToken ct = default)
    {
        var req = new AccountReportProfilePhotoFunc
        {
            Peer = peer,
            PhotoId = photoId,
            Reason = reason,
            Message = message,
        };
        return _client.CallAsync(req, ct);
    }
}
