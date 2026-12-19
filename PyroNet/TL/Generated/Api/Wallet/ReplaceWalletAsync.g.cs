using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletState> ReplaceWalletAsync(IInputWalletReplacement wallet, IInputCheckPasswordSRP? password = null, CancellationToken ct = default)
    {
        var req = new WalletReplaceWalletFunc
        {
            Wallet = wallet,
            Password = password,
        };
        return _client.CallAsync(req, ct);
    }
}
