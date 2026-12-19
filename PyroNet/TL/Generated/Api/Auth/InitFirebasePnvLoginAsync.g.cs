using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthFirebasePnvIntent> InitFirebasePnvLoginAsync(int apiId, string apiHash, List<long>? exceptIds = null, CancellationToken ct = default)
    {
        var req = new AuthInitFirebasePnvLoginFunc
        {
            ApiId = apiId,
            ApiHash = apiHash,
            ExceptIds = exceptIds,
        };
        return _client.CallAsync(req, ct);
    }
}
