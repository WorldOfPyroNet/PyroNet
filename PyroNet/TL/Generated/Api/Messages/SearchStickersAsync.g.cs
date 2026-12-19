using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesFoundStickers> SearchStickersAsync(string q, string emoticon, List<string> langCode, int offset, int limit, long hash, bool emojis = false, CancellationToken ct = default)
    {
        var req = new MessagesSearchStickersFunc
        {
            Q = q,
            Emoticon = emoticon,
            LangCode = langCode,
            Offset = offset,
            Limit = limit,
            Hash = hash,
            Emojis = emojis,
        };
        return _client.CallAsync(req, ct);
    }
}
