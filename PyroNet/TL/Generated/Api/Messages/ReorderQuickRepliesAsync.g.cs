using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReorderQuickRepliesAsync(List<int> order, CancellationToken ct = default)
    {
        var req = new MessagesReorderQuickRepliesFunc
        {
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
