using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAvailableReactions> GetAvailableReactionsAsync(int hash, CancellationToken ct = default)
    {
        var req = new MessagesGetAvailableReactionsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
