using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> DeleteChatAsync(long chatId, CancellationToken ct = default)
    {
        var req = new MessagesDeleteChatFunc
        {
            ChatId = chatId,
        };
        return _client.CallAsync(req, ct);
    }
}
