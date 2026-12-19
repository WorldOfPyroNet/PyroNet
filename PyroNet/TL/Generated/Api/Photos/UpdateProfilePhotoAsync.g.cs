using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhotosApi
{
    public Task<IPhotosPhoto> UpdateProfilePhotoAsync(IInputPhoto id, bool fallback = false, IInputUser? bot = null, CancellationToken ct = default)
    {
        var req = new PhotosUpdateProfilePhotoFunc
        {
            Id = id,
            Fallback = fallback,
            Bot = bot,
        };
        return _client.CallAsync(req, ct);
    }
}
