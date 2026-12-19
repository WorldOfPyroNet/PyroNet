using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class SmsjobsApi
{
    public Task<bool> UpdateSettingsAsync(bool allowInternational = false, CancellationToken ct = default)
    {
        var req = new SmsjobsUpdateSettingsFunc
        {
            AllowInternational = allowInternational,
        };
        return _client.CallAsync(req, ct);
    }
}
