using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthSentCode> ResetLoginEmailAsync(string phoneNumber, string phoneCodeHash, CancellationToken ct = default)
    {
        var req = new AuthResetLoginEmailFunc
        {
            PhoneNumber = phoneNumber,
            PhoneCodeHash = phoneCodeHash,
        };
        return _client.CallAsync(req, ct);
    }
}
