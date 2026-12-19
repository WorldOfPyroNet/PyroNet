using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ClearRecentReactionsAsync(CancellationToken ct = default)
    {
        var req = new MessagesClearRecentReactionsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
