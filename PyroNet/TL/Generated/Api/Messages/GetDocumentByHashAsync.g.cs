using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IDocument> GetDocumentByHashAsync(byte[] sha256, long size, string mimeType, CancellationToken ct = default)
    {
        var req = new MessagesGetDocumentByHashFunc
        {
            Sha256 = sha256,
            Size = size,
            MimeType = mimeType,
        };
        return _client.CallAsync(req, ct);
    }
}
