using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpRecentMeUrls> GetRecentMeUrlsAsync(string referer, CancellationToken ct = default)
    {
        var req = new HelpGetRecentMeUrlsFunc
        {
            Referer = referer,
        };
        return _client.CallAsync(req, ct);
    }
}
