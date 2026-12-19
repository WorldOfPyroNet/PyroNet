using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IBotMenuButton> GetBotMenuButtonAsync(IInputUser userId, CancellationToken ct = default)
    {
        var req = new BotsGetBotMenuButtonFunc
        {
            UserId = userId,
        };
        return _client.CallAsync(req, ct);
    }
}
