using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ClickSponsoredMessageAsync(byte[] randomId, bool media = false, bool fullscreen = false, CancellationToken ct = default)
    {
        var req = new MessagesClickSponsoredMessageFunc
        {
            RandomId = randomId,
            Media = media,
            Fullscreen = fullscreen,
        };
        return _client.CallAsync(req, ct);
    }
}
