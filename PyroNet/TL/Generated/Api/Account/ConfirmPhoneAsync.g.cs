using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ConfirmPhoneAsync(string phoneCodeHash, string phoneCode, CancellationToken ct = default)
    {
        var req = new AccountConfirmPhoneFunc
        {
            PhoneCodeHash = phoneCodeHash,
            PhoneCode = phoneCode,
        };
        return _client.CallAsync(req, ct);
    }
}
