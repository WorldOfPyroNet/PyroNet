using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAuthSentCode> SendChangePhoneCodeAsync(string phoneNumber, ICodeSettings settings, CancellationToken ct = default)
    {
        var req = new AccountSendChangePhoneCodeFunc
        {
            PhoneNumber = phoneNumber,
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
