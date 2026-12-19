using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UploadApi
{
    public Task<IUploadWebFile> GetWebFileAsync(IInputWebFileLocation location, int offset, int limit, CancellationToken ct = default)
    {
        var req = new UploadGetWebFileFunc
        {
            Location = location,
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
