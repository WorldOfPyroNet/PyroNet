using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UploadApi
{
    public Task<IUploadCdnFile> GetCdnFileAsync(byte[] fileToken, long offset, int limit, CancellationToken ct = default)
    {
        var req = new UploadGetCdnFileFunc
        {
            FileToken = fileToken,
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
