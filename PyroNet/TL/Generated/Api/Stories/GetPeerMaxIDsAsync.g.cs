using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<List<IRecentStory>> GetPeerMaxIDsAsync(List<IInputPeer> id, CancellationToken ct = default)
    {
        var req = new StoriesGetPeerMaxIDsFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
