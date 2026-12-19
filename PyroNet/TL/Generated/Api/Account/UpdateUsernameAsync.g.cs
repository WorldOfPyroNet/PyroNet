using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IUser> UpdateUsernameAsync(string username, CancellationToken ct = default)
    {
        var req = new AccountUpdateUsernameFunc
        {
            Username = username,
        };
        return _client.CallAsync(req, ct);
    }
}
