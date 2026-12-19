using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesFeaturedStickers> GetFeaturedEmojiStickersAsync(long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetFeaturedEmojiStickersFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
