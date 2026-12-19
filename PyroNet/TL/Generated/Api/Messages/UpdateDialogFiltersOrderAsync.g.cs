using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> UpdateDialogFiltersOrderAsync(List<int> order, CancellationToken ct = default)
    {
        var req = new MessagesUpdateDialogFiltersOrderFunc
        {
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
