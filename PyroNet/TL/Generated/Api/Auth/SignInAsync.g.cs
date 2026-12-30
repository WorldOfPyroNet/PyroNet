using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthAuthorization> SignInAsync(string phoneNumber, string phoneCodeHash, bool autoCodeEntry = false, string? phoneCode = null, IEmailVerification? emailVerification = null, CancellationToken ct = default)
    {
        var req = new AuthSignInFunc
        {
            PhoneNumber = phoneNumber,
            PhoneCodeHash = phoneCodeHash,
            AutoCodeEntry = autoCodeEntry,
            PhoneCode = phoneCode,
            EmailVerification = emailVerification,
        };
        return _client.CallAsync(req, ct);
    }
}
