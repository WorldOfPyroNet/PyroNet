using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> GetAllDraftsAsync(CancellationToken ct = default)
    {
        var req = new MessagesGetAllDraftsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
