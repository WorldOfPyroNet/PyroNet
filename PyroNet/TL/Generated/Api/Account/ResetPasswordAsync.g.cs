using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountResetPasswordResult> ResetPasswordAsync(CancellationToken ct = default)
    {
        var req = new AccountResetPasswordFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
