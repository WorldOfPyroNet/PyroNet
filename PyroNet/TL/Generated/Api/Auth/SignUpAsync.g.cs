using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthAuthorization> SignUpAsync(string phoneNumber, string phoneCodeHash, string firstName, string lastName, bool noJoinedNotifications = false, CancellationToken ct = default)
    {
        var req = new AuthSignUpFunc
        {
            PhoneNumber = phoneNumber,
            PhoneCodeHash = phoneCodeHash,
            FirstName = firstName,
            LastName = lastName,
            NoJoinedNotifications = noJoinedNotifications,
        };
        return _client.CallAsync(req, ct);
    }
}
