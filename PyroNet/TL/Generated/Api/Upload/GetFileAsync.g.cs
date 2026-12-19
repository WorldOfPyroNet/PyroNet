using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UploadApi
{
    public Task<IUploadFile> GetFileAsync(IInputFileLocation location, long offset, int limit, bool precise = false, bool cdnSupported = false, CancellationToken ct = default)
    {
        var req = new UploadGetFileFunc
        {
            Location = location,
            Offset = offset,
            Limit = limit,
            Precise = precise,
            CdnSupported = cdnSupported,
        };
        return _client.CallAsync(req, ct);
    }
}
