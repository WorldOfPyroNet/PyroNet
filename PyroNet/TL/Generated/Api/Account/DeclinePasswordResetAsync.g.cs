using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> DeclinePasswordResetAsync(CancellationToken ct = default)
    {
        var req = new AccountDeclinePasswordResetFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
