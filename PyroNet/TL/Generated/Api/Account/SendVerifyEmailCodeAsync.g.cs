using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountSentEmailCode> SendVerifyEmailCodeAsync(IEmailVerifyPurpose purpose, string email, CancellationToken ct = default)
    {
        var req = new AccountSendVerifyEmailCodeFunc
        {
            Purpose = purpose,
            Email = email,
        };
        return _client.CallAsync(req, ct);
    }
}
