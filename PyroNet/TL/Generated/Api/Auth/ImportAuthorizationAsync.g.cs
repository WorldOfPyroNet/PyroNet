using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthAuthorization> ImportAuthorizationAsync(long id, byte[] bytes, CancellationToken ct = default)
    {
        var req = new AuthImportAuthorizationFunc
        {
            Id = id,
            Bytes = bytes,
        };
        return _client.CallAsync(req, ct);
    }
}
