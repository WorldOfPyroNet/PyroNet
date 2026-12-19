using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IDocument> UploadRingtoneAsync(IInputFile file, string fileName, string mimeType, CancellationToken ct = default)
    {
        var req = new AccountUploadRingtoneFunc
        {
            File = file,
            FileName = fileName,
            MimeType = mimeType,
        };
        return _client.CallAsync(req, ct);
    }
}
