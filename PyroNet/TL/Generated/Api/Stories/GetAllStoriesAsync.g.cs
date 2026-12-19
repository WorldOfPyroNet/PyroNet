using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoriesAllStories> GetAllStoriesAsync(bool next = false, bool hidden = false, string? state = null, CancellationToken ct = default)
    {
        var req = new StoriesGetAllStoriesFunc
        {
            Next = next,
            Hidden = hidden,
            State = state,
        };
        return _client.CallAsync(req, ct);
    }
}
