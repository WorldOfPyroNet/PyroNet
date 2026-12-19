using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IEmojiURL> GetEmojiURLAsync(string langCode, CancellationToken ct = default)
    {
        var req = new MessagesGetEmojiURLFunc
        {
            LangCode = langCode,
        };
        return _client.CallAsync(req, ct);
    }
}
