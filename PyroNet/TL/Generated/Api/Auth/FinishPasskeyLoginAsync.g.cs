using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthAuthorization> FinishPasskeyLoginAsync(IInputPasskeyCredential credential, int? fromDcId = null, long? fromAuthKeyId = null, CancellationToken ct = default)
    {
        var req = new AuthFinishPasskeyLoginFunc
        {
            Credential = credential,
            FromDcId = fromDcId,
            FromAuthKeyId = fromAuthKeyId,
        };
        return _client.CallAsync(req, ct);
    }
}
