using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class WalletApi
{
    public Task<ITonConnectSession> TonConnectCreateSessionAsync(string dappClientId, string manifestUrl, CancellationToken ct = default)
    {
        var req = new WalletTonConnectCreateSessionFunc
        {
            DappClientId = dappClientId,
            ManifestUrl = manifestUrl,
        };
        return _client.CallAsync(req, ct);
    }
}
