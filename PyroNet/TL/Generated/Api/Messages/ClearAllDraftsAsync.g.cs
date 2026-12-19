using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ClearAllDraftsAsync(CancellationToken ct = default)
    {
        var req = new MessagesClearAllDraftsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
