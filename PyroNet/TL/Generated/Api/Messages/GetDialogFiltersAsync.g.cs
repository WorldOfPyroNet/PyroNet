using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesDialogFilters> GetDialogFiltersAsync(CancellationToken ct = default)
    {
        var req = new MessagesGetDialogFiltersFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
