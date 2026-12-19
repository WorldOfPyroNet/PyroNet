using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IFeedSettings> GetSettingsAsync(CancellationToken ct = default)
    {
        var req = new FeedGetSettingsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
