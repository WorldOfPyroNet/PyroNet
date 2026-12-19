using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> AcceptAuthorizationAsync(long botId, string scope, string publicKey, List<ISecureValueHash> valueHashes, ISecureCredentialsEncrypted credentials, CancellationToken ct = default)
    {
        var req = new AccountAcceptAuthorizationFunc
        {
            BotId = botId,
            Scope = scope,
            PublicKey = publicKey,
            ValueHashes = valueHashes,
            Credentials = credentials,
        };
        return _client.CallAsync(req, ct);
    }
}
