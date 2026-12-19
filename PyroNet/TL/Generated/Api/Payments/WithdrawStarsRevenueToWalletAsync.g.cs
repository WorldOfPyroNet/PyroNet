using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<bool> WithdrawStarsRevenueToWalletAsync(IInputPeer peer, byte[] tmpPassword, bool ton = false, long? amount = null, CancellationToken ct = default)
    {
        var req = new PaymentsWithdrawStarsRevenueToWalletFunc
        {
            Peer = peer,
            TmpPassword = tmpPassword,
            Ton = ton,
            Amount = amount,
        };
        return _client.CallAsync(req, ct);
    }
}
