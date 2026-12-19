using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IDialogFilterSuggested>> GetSuggestedDialogFiltersAsync(CancellationToken ct = default)
    {
        var req = new MessagesGetSuggestedDialogFiltersFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
