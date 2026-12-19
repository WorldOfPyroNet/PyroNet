using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ClearRecentStickersAsync(bool attached = false, CancellationToken ct = default)
    {
        var req = new MessagesClearRecentStickersFunc
        {
            Attached = attached,
        };
        return _client.CallAsync(req, ct);
    }
}
