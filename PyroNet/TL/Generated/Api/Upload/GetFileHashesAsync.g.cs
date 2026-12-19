using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UploadApi
{
    public Task<List<IFileHash>> GetFileHashesAsync(IInputFileLocation location, long offset, CancellationToken ct = default)
    {
        var req = new UploadGetFileHashesFunc
        {
            Location = location,
            Offset = offset,
        };
        return _client.CallAsync(req, ct);
    }
}
