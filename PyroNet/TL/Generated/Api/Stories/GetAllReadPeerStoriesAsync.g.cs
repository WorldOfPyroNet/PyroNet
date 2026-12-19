using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IUpdates> GetAllReadPeerStoriesAsync(CancellationToken ct = default)
    {
        var req = new StoriesGetAllReadPeerStoriesFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
