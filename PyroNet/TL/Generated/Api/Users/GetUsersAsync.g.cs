using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UsersApi
{
    public Task<List<IUser>> GetUsersAsync(List<IInputUser> id, CancellationToken ct = default)
    {
        var req = new UsersGetUsersFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
