using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesReactions> GetTopReactionsAsync(int limit, long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetTopReactionsFunc
        {
            Limit = limit,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
