using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ResendPasswordEmailAsync(CancellationToken ct = default)
    {
        var req = new AccountResendPasswordEmailFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
