using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<ISearchPostsFlood> CheckSearchPostsFloodAsync(string? query = null, CancellationToken ct = default)
    {
        var req = new ChannelsCheckSearchPostsFloodFunc
        {
            Query = query,
        };
        return _client.CallAsync(req, ct);
    }
}
