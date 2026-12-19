using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountEmailVerified> VerifyEmailAsync(IEmailVerifyPurpose purpose, IEmailVerification verification, CancellationToken ct = default)
    {
        var req = new AccountVerifyEmailFunc
        {
            Purpose = purpose,
            Verification = verification,
        };
        return _client.CallAsync(req, ct);
    }
}
