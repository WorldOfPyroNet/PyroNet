using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<bool> CheckShortNameAsync(string shortName, CancellationToken ct = default)
    {
        var req = new StickersCheckShortNameFunc
        {
            ShortName = shortName,
        };
        return _client.CallAsync(req, ct);
    }
}
