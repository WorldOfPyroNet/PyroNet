using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AuthApi
{
    public Task<IAuthSentCode> CheckPaidAuthAsync(string phoneNumber, string phoneCodeHash, long formId, CancellationToken ct = default)
    {
        var req = new AuthCheckPaidAuthFunc
        {
            PhoneNumber = phoneNumber,
            PhoneCodeHash = phoneCodeHash,
            FormId = formId,
        };
        return _client.CallAsync(req, ct);
    }
}
