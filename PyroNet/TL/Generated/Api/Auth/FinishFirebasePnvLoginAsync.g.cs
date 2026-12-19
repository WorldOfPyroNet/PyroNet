using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthAuthorization> FinishFirebasePnvLoginAsync(string googleToken, CancellationToken ct = default)
    {
        var req = new AuthFinishFirebasePnvLoginFunc
        {
            GoogleToken = googleToken,
        };
        return _client.CallAsync(req, ct);
    }
}
