using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletUserAddresses> GetUserAddressesAsync(List<IInputUser> id, List<string> addresses, bool force = false, CancellationToken ct = default)
    {
        var req = new WalletGetUserAddressesFunc
        {
            Id = id,
            Addresses = addresses,
            Force = force,
        };
        return _client.CallAsync(req, ct);
    }
}
