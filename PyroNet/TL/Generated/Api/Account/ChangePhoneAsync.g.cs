using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUser> ChangePhoneAsync(string phoneNumber, string phoneCodeHash, string phoneCode, CancellationToken ct = default)
    {
        var req = new AccountChangePhoneFunc
        {
            PhoneNumber = phoneNumber,
            PhoneCodeHash = phoneCodeHash,
            PhoneCode = phoneCode,
        };
        return _client.CallAsync(req, ct);
    }
}
