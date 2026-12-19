using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthAuthorization> ImportBotAuthorizationAsync(int flags, int apiId, string apiHash, string botAuthToken, CancellationToken ct = default)
    {
        var req = new AuthImportBotAuthorizationFunc
        {
            Flags = flags,
            ApiId = apiId,
            ApiHash = apiHash,
            BotAuthToken = botAuthToken,
        };
        return _client.CallAsync(req, ct);
    }
}
