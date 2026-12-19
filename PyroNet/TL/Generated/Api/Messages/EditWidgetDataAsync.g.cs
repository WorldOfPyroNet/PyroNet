using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> EditWidgetDataAsync(long widgetId, string publicData, int? cacheTime = null, CancellationToken ct = default)
    {
        var req = new MessagesEditWidgetDataFunc
        {
            WidgetId = widgetId,
            PublicData = publicData,
            CacheTime = cacheTime,
        };
        return _client.CallAsync(req, ct);
    }
}
