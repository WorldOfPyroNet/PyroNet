using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthSentCode> ResendCodeAsync(string phoneNumber, string phoneCodeHash, string? reason = null, CancellationToken ct = default)
    {
        var req = new AuthResendCodeFunc
        {
            PhoneNumber = phoneNumber,
            PhoneCodeHash = phoneCodeHash,
            Reason = reason,
        };
        return _client.CallAsync(req, ct);
    }
}
