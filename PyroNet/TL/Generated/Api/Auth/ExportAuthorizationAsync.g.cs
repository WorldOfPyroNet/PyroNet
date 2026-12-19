using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthExportedAuthorization> ExportAuthorizationAsync(int dcId, CancellationToken ct = default)
    {
        var req = new AuthExportAuthorizationFunc
        {
            DcId = dcId,
        };
        return _client.CallAsync(req, ct);
    }
}
