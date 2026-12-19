using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UploadApi
{
    public Task<bool> SaveFilePartAsync(long fileId, int filePart, byte[] bytes, CancellationToken ct = default)
    {
        var req = new UploadSaveFilePartFunc
        {
            FileId = fileId,
            FilePart = filePart,
            Bytes = bytes,
        };
        return _client.CallAsync(req, ct);
    }
}
