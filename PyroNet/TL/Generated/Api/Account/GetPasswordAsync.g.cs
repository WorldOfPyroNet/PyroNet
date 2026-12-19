using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IAccountPassword> GetPasswordAsync(CancellationToken ct = default)
    {
        var req = new AccountGetPasswordFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
