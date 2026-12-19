using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ConfirmBotConnectionAsync(IInputUser botId, CancellationToken ct = default)
    {
        var req = new AccountConfirmBotConnectionFunc
        {
            BotId = botId,
        };
        return _client.CallAsync(req, ct);
    }
}
