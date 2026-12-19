using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UpdatesApi
{
    public Task<IUpdatesState> GetStateAsync(CancellationToken ct = default)
    {
        var req = new UpdatesGetStateFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
