using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IEmojiLanguage>> GetEmojiKeywordsLanguagesAsync(List<string> langCodes, CancellationToken ct = default)
    {
        var req = new MessagesGetEmojiKeywordsLanguagesFunc
        {
            LangCodes = langCodes,
        };
        return _client.CallAsync(req, ct);
    }
}
