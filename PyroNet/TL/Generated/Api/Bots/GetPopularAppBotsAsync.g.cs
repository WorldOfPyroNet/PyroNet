using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IBotsPopularAppBots> GetPopularAppBotsAsync(string offset, int limit, CancellationToken ct = default)
    {
        var req = new BotsGetPopularAppBotsFunc
        {
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
