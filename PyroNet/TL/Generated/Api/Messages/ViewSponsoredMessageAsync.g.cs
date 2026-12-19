using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ViewSponsoredMessageAsync(byte[] randomId, CancellationToken ct = default)
    {
        var req = new MessagesViewSponsoredMessageFunc
        {
            RandomId = randomId,
        };
        return _client.CallAsync(req, ct);
    }
}
