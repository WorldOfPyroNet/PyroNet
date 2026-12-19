using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesEmojiGameInfo> GetEmojiGameInfoAsync(CancellationToken ct = default)
    {
        var req = new MessagesGetEmojiGameInfoFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
