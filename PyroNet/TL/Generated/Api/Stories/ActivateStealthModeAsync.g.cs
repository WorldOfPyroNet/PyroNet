using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IUpdates> ActivateStealthModeAsync(bool past = false, bool future = false, CancellationToken ct = default)
    {
        var req = new StoriesActivateStealthModeFunc
        {
            Past = past,
            Future = future,
        };
        return _client.CallAsync(req, ct);
    }
}
