using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> CanSendMessageAsync(IInputUser bot, CancellationToken ct = default)
    {
        var req = new BotsCanSendMessageFunc
        {
            Bot = bot,
        };
        return _client.CallAsync(req, ct);
    }
}
