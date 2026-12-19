using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IDocument>> GetCustomEmojiDocumentsAsync(List<long> documentId, CancellationToken ct = default)
    {
        var req = new MessagesGetCustomEmojiDocumentsFunc
        {
            DocumentId = documentId,
        };
        return _client.CallAsync(req, ct);
    }
}
