using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhotosApi
{
    public Task<List<long>> DeletePhotosAsync(List<IInputPhoto> id, CancellationToken ct = default)
    {
        var req = new PhotosDeletePhotosFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
