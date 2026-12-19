using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAllStickers> GetEmojiStickersAsync(long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetEmojiStickersFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
