using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IWallPaper> UploadWallPaperAsync(IInputFile file, string mimeType, IWallPaperSettings settings, bool forChat = false, CancellationToken ct = default)
    {
        var req = new AccountUploadWallPaperFunc
        {
            File = file,
            MimeType = mimeType,
            Settings = settings,
            ForChat = forChat,
        };
        return _client.CallAsync(req, ct);
    }
}
