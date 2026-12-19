using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IEmojiKeywordsDifference> GetEmojiKeywordsAsync(string langCode, CancellationToken ct = default)
    {
        var req = new MessagesGetEmojiKeywordsFunc
        {
            LangCode = langCode,
        };
        return _client.CallAsync(req, ct);
    }
}
