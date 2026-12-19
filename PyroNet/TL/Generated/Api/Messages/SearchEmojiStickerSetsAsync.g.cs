using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesFoundStickerSets> SearchEmojiStickerSetsAsync(string q, long hash, bool excludeFeatured = false, CancellationToken ct = default)
    {
        var req = new MessagesSearchEmojiStickerSetsFunc
        {
            Q = q,
            Hash = hash,
            ExcludeFeatured = excludeFeatured,
        };
        return _client.CallAsync(req, ct);
    }
}
