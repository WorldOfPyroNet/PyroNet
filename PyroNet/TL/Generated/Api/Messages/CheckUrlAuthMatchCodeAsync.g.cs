using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> CheckUrlAuthMatchCodeAsync(string url, string matchCode, CancellationToken ct = default)
    {
        var req = new MessagesCheckUrlAuthMatchCodeFunc
        {
            Url = url,
            MatchCode = matchCode,
        };
        return _client.CallAsync(req, ct);
    }
}
