using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAuthSentCode> SendConfirmPhoneCodeAsync(string hash, ICodeSettings settings, CancellationToken ct = default)
    {
        var req = new AccountSendConfirmPhoneCodeFunc
        {
            Hash = hash,
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
