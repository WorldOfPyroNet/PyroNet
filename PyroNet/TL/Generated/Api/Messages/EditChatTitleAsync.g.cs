using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> EditChatTitleAsync(long chatId, string title, CancellationToken ct = default)
    {
        var req = new MessagesEditChatTitleFunc
        {
            ChatId = chatId,
            Title = title,
        };
        return _client.CallAsync(req, ct);
    }
}
