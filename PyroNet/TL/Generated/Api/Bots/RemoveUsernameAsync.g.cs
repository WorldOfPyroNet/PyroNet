using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> RemoveUsernameAsync(IInputUser bot, string username, CancellationToken ct = default)
    {
        var req = new BotsRemoveUsernameFunc
        {
            Bot = bot,
            Username = username,
        };
        return _client.CallAsync(req, ct);
    }
}
