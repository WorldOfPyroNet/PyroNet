using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UploadApi
{
    public Task<bool> SaveBigFilePartAsync(long fileId, int filePart, int fileTotalParts, byte[] bytes, CancellationToken ct = default)
    {
        var req = new UploadSaveBigFilePartFunc
        {
            FileId = fileId,
            FilePart = filePart,
            FileTotalParts = fileTotalParts,
            Bytes = bytes,
        };
        return _client.CallAsync(req, ct);
    }
}
