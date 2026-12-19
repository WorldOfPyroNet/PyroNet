using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ToggleNoPaidMessagesExceptionAsync(IInputUser userId, bool refundCharged = false, bool requirePayment = false, IInputPeer? parentPeer = null, CancellationToken ct = default)
    {
        var req = new AccountToggleNoPaidMessagesExceptionFunc
        {
            UserId = userId,
            RefundCharged = refundCharged,
            RequirePayment = requirePayment,
            ParentPeer = parentPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
