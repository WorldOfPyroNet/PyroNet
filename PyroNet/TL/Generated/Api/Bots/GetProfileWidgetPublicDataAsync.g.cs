using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IMessagesWidgetPublicData> GetProfileWidgetPublicDataAsync(IInputUser bot, long hash, CancellationToken ct = default)
    {
        var req = new BotsGetProfileWidgetPublicDataFunc
        {
            Bot = bot,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
