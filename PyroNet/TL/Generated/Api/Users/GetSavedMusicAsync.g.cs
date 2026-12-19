using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UsersApi
{
    public Task<IUsersSavedMusic> GetSavedMusicAsync(IInputUser id, int offset, int limit, long hash, CancellationToken ct = default)
    {
        var req = new UsersGetSavedMusicFunc
        {
            Id = id,
            Offset = offset,
            Limit = limit,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
