using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IUpdates> AllowSendMessageAsync(IInputUser bot, CancellationToken ct = default)
    {
        var req = new BotsAllowSendMessageFunc
        {
            Bot = bot,
        };
        return _client.CallAsync(req, ct);
    }
}
