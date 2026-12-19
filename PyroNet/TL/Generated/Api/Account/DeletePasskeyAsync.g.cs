using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> DeletePasskeyAsync(string id, CancellationToken ct = default)
    {
        var req = new AccountDeletePasskeyFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
