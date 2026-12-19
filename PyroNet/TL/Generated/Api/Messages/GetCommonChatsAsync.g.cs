using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesChats> GetCommonChatsAsync(IInputUser userId, long maxId, int limit, CancellationToken ct = default)
    {
        var req = new MessagesGetCommonChatsFunc
        {
            UserId = userId,
            MaxId = maxId,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
