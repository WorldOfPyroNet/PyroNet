using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletState> EnableBackupAsync(List<byte[]> parts, byte[]? newPublicKey = null, IWalletOwnershipProof? proof = null, CancellationToken ct = default)
    {
        var req = new WalletEnableBackupFunc
        {
            Parts = parts,
            NewPublicKey = newPublicKey,
            Proof = proof,
        };
        return _client.CallAsync(req, ct);
    }
}
