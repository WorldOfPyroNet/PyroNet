using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> ToggleUserEmojiStatusPermissionAsync(IInputUser bot, bool enabled, CancellationToken ct = default)
    {
        var req = new BotsToggleUserEmojiStatusPermissionFunc
        {
            Bot = bot,
            Enabled = enabled,
        };
        return _client.CallAsync(req, ct);
    }
}
