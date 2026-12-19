using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IEmojiKeywordsDifference> GetEmojiKeywordsDifferenceAsync(string langCode, int fromVersion, CancellationToken ct = default)
    {
        var req = new MessagesGetEmojiKeywordsDifferenceFunc
        {
            LangCode = langCode,
            FromVersion = fromVersion,
        };
        return _client.CallAsync(req, ct);
    }
}
