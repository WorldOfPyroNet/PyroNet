using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesReactions> GetRecentReactionsAsync(int limit, long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetRecentReactionsFunc
        {
            Limit = limit,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
