using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesInvitedUsers> AddChatUserAsync(long chatId, IInputUser userId, int fwdLimit, CancellationToken ct = default)
    {
        var req = new MessagesAddChatUserFunc
        {
            ChatId = chatId,
            UserId = userId,
            FwdLimit = fwdLimit,
        };
        return _client.CallAsync(req, ct);
    }
}
