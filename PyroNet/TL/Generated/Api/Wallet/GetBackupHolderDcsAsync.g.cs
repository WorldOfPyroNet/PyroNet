using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<List<IWalletHolderDc>> GetBackupHolderDcsAsync(CancellationToken ct = default)
    {
        var req = new WalletGetBackupHolderDcsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
