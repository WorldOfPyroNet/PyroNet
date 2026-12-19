using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> MigrateChatAsync(long chatId, CancellationToken ct = default)
    {
        var req = new MessagesMigrateChatFunc
        {
            ChatId = chatId,
        };
        return _client.CallAsync(req, ct);
    }
}
