using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> SetBotMenuButtonAsync(IInputUser userId, IBotMenuButton button, CancellationToken ct = default)
    {
        var req = new BotsSetBotMenuButtonFunc
        {
            UserId = userId,
            Button = button,
        };
        return _client.CallAsync(req, ct);
    }
}
