using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UsersApi
{
    public Task<IUsersUserFull> GetFullUserAsync(IInputUser id, CancellationToken ct = default)
    {
        var req = new UsersGetFullUserFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
