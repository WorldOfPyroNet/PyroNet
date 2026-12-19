using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> DeleteChatUserAsync(long chatId, IInputUser userId, bool revokeHistory = false, CancellationToken ct = default)
    {
        var req = new MessagesDeleteChatUserFunc
        {
            ChatId = chatId,
            UserId = userId,
            RevokeHistory = revokeHistory,
        };
        return _client.CallAsync(req, ct);
    }
}
