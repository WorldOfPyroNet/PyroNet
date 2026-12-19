using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthSentCode> SendCodeAsync(string phoneNumber, int apiId, string apiHash, ICodeSettings settings, CancellationToken ct = default)
    {
        var req = new AuthSendCodeFunc
        {
            PhoneNumber = phoneNumber,
            ApiId = apiId,
            ApiHash = apiHash,
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
