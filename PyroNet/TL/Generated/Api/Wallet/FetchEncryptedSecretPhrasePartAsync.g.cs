using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<IWalletEncryptedSecretPhrasePart> FetchEncryptedSecretPhrasePartAsync(string token, byte[] publicKey, CancellationToken ct = default)
    {
        var req = new WalletFetchEncryptedSecretPhrasePartFunc
        {
            Token = token,
            PublicKey = publicKey,
        };
        return _client.CallAsync(req, ct);
    }
}
