using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> FinishTakeoutSessionAsync(bool success = false, CancellationToken ct = default)
    {
        var req = new AccountFinishTakeoutSessionFunc
        {
            Success = success,
        };
        return _client.CallAsync(req, ct);
    }
}
