using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesWebPage> GetWebPageAsync(string url, int hash, CancellationToken ct = default)
    {
        var req = new MessagesGetWebPageFunc
        {
            Url = url,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
