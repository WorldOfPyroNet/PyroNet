using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IEmojiList> SearchCustomEmojiAsync(string emoticon, long hash, CancellationToken ct = default)
    {
        var req = new MessagesSearchCustomEmojiFunc
        {
            Emoticon = emoticon,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
