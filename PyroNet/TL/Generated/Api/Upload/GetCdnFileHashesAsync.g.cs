using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UploadApi
{
    public Task<List<IFileHash>> GetCdnFileHashesAsync(byte[] fileToken, long offset, CancellationToken ct = default)
    {
        var req = new UploadGetCdnFileHashesFunc
        {
            FileToken = fileToken,
            Offset = offset,
        };
        return _client.CallAsync(req, ct);
    }
}
