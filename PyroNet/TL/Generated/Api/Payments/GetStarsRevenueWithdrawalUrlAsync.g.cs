using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsStarsRevenueWithdrawalUrl> GetStarsRevenueWithdrawalUrlAsync(IInputPeer peer, IInputCheckPasswordSRP password, bool ton = false, long? amount = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetStarsRevenueWithdrawalUrlFunc
        {
            Peer = peer,
            Password = password,
            Ton = ton,
            Amount = amount,
        };
        return _client.CallAsync(req, ct);
    }
}
