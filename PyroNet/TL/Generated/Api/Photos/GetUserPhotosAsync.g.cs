using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhotosApi
{
    public Task<IPhotosPhotos> GetUserPhotosAsync(IInputUser userId, int offset, long maxId, int limit, CancellationToken ct = default)
    {
        var req = new PhotosGetUserPhotosFunc
        {
            UserId = userId,
            Offset = offset,
            MaxId = maxId,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
