using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IBotsExportedBotToken> ExportBotTokenAsync(IInputUser bot, bool revoke, CancellationToken ct = default)
    {
        var req = new BotsExportBotTokenFunc
        {
            Bot = bot,
            Revoke = revoke,
        };
        return _client.CallAsync(req, ct);
    }
}
