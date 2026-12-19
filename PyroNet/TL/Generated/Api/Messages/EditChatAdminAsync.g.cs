using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> EditChatAdminAsync(long chatId, IInputUser userId, bool isAdmin, CancellationToken ct = default)
    {
        var req = new MessagesEditChatAdminFunc
        {
            ChatId = chatId,
            UserId = userId,
            IsAdmin = isAdmin,
        };
        return _client.CallAsync(req, ct);
    }
}
