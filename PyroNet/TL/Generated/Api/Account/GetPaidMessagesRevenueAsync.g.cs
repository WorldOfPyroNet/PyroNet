using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountPaidMessagesRevenue> GetPaidMessagesRevenueAsync(IInputUser userId, IInputPeer? parentPeer = null, CancellationToken ct = default)
    {
        var req = new AccountGetPaidMessagesRevenueFunc
        {
            UserId = userId,
            ParentPeer = parentPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
