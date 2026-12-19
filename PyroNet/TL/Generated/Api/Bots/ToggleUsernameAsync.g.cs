using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> ToggleUsernameAsync(IInputUser bot, string username, bool active, CancellationToken ct = default)
    {
        var req = new BotsToggleUsernameFunc
        {
            Bot = bot,
            Username = username,
            Active = active,
        };
        return _client.CallAsync(req, ct);
    }
}
