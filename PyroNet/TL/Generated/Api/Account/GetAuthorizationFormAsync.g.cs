using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountAuthorizationForm> GetAuthorizationFormAsync(long botId, string scope, string publicKey, CancellationToken ct = default)
    {
        var req = new AccountGetAuthorizationFormFunc
        {
            BotId = botId,
            Scope = scope,
            PublicKey = publicKey,
        };
        return _client.CallAsync(req, ct);
    }
}
