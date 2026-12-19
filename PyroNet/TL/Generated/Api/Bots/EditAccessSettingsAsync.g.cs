using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> EditAccessSettingsAsync(IInputUser bot, bool restricted = false, List<IInputUser>? addUsers = null, CancellationToken ct = default)
    {
        var req = new BotsEditAccessSettingsFunc
        {
            Bot = bot,
            Restricted = restricted,
            AddUsers = addUsers,
        };
        return _client.CallAsync(req, ct);
    }
}
