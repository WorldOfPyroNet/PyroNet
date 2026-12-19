using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IUsersUsers> GetBotRecommendationsAsync(IInputUser bot, CancellationToken ct = default)
    {
        var req = new BotsGetBotRecommendationsFunc
        {
            Bot = bot,
        };
        return _client.CallAsync(req, ct);
    }
}
