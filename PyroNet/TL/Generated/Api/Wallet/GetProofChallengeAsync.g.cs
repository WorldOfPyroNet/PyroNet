using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletProofChallenge> GetProofChallengeAsync(CancellationToken ct = default)
    {
        var req = new WalletGetProofChallengeFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
