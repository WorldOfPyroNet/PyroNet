using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class HelpApi
{
    public Task<IHelpTimezonesList> GetTimezonesListAsync(int hash, CancellationToken ct = default)
    {
        var req = new HelpGetTimezonesListFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
