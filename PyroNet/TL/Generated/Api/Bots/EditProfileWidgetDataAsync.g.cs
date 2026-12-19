using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> EditProfileWidgetDataAsync(string publicData, int? cacheTime = null, CancellationToken ct = default)
    {
        var req = new BotsEditProfileWidgetDataFunc
        {
            PublicData = publicData,
            CacheTime = cacheTime,
        };
        return _client.CallAsync(req, ct);
    }
}
