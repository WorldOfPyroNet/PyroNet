using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IBotsAccessSettings> GetAccessSettingsAsync(IInputUser bot, CancellationToken ct = default)
    {
        var req = new BotsGetAccessSettingsFunc
        {
            Bot = bot,
        };
        return _client.CallAsync(req, ct);
    }
}
