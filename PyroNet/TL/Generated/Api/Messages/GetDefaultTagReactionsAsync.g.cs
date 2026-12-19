using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesReactions> GetDefaultTagReactionsAsync(long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetDefaultTagReactionsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
