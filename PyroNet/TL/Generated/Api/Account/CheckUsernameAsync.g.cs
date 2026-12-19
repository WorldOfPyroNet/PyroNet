using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> CheckUsernameAsync(string username, CancellationToken ct = default)
    {
        var req = new AccountCheckUsernameFunc
        {
            Username = username,
        };
        return _client.CallAsync(req, ct);
    }
}
