using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ToggleUsernameAsync(string username, bool active, CancellationToken ct = default)
    {
        var req = new AccountToggleUsernameFunc
        {
            Username = username,
            Active = active,
        };
        return _client.CallAsync(req, ct);
    }
}
