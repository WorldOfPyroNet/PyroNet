using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UploadApi
{
    public Task<List<IFileHash>> ReuploadCdnFileAsync(byte[] fileToken, byte[] requestToken, CancellationToken ct = default)
    {
        var req = new UploadReuploadCdnFileFunc
        {
            FileToken = fileToken,
            RequestToken = requestToken,
        };
        return _client.CallAsync(req, ct);
    }
}
