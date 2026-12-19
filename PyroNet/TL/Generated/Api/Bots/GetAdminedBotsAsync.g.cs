using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<List<IUser>> GetAdminedBotsAsync(CancellationToken ct = default)
    {
        var req = new BotsGetAdminedBotsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
