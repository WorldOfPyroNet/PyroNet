using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletState> DisableBackupAsync(IInputCheckPasswordSRP? password = null, byte[]? newPublicKey = null, IWalletOwnershipProof? proof = null, CancellationToken ct = default)
    {
        var req = new WalletDisableBackupFunc
        {
            Password = password,
            NewPublicKey = newPublicKey,
            Proof = proof,
        };
        return _client.CallAsync(req, ct);
    }
}
