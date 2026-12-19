using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetPersonalChannelHistoryAsync(IInputUser userId, int limit, int maxId, int minId, long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetPersonalChannelHistoryFunc
        {
            UserId = userId,
            Limit = limit,
            MaxId = maxId,
            MinId = minId,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
