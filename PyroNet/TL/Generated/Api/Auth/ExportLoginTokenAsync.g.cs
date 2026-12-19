using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthLoginToken> ExportLoginTokenAsync(int apiId, string apiHash, List<long> exceptIds, CancellationToken ct = default)
    {
        var req = new AuthExportLoginTokenFunc
        {
            ApiId = apiId,
            ApiHash = apiHash,
            ExceptIds = exceptIds,
        };
        return _client.CallAsync(req, ct);
    }
}
