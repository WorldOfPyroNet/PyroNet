using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<bool> ToggleAllStoriesHiddenAsync(bool hidden, CancellationToken ct = default)
    {
        var req = new StoriesToggleAllStoriesHiddenFunc
        {
            Hidden = hidden,
        };
        return _client.CallAsync(req, ct);
    }
}
