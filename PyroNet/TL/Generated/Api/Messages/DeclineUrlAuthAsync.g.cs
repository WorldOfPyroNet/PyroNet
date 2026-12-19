using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> DeclineUrlAuthAsync(string url, CancellationToken ct = default)
    {
        var req = new MessagesDeclineUrlAuthFunc
        {
            Url = url,
        };
        return _client.CallAsync(req, ct);
    }
}
