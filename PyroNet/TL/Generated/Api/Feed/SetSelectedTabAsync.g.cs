using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<IFeedSettings> SetSelectedTabAsync(bool openAdded, CancellationToken ct = default)
    {
        var req = new FeedSetSelectedTabFunc
        {
            OpenAdded = openAdded,
        };
        return _client.CallAsync(req, ct);
    }
}
