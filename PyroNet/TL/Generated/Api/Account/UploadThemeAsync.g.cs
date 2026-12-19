using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IDocument> UploadThemeAsync(IInputFile file, string fileName, string mimeType, IInputFile? thumb = null, CancellationToken ct = default)
    {
        var req = new AccountUploadThemeFunc
        {
            File = file,
            FileName = fileName,
            MimeType = mimeType,
            Thumb = thumb,
        };
        return _client.CallAsync(req, ct);
    }
}
