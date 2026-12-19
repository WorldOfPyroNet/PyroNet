using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UsersApi
{
    public Task<IUsersSavedMusic> GetSavedMusicByIDAsync(IInputUser id, List<IInputDocument> documents, CancellationToken ct = default)
    {
        var req = new UsersGetSavedMusicByIDFunc
        {
            Id = id,
            Documents = documents,
        };
        return _client.CallAsync(req, ct);
    }
}
