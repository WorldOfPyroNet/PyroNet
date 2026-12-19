using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> ResetBotCommandsAsync(IBotCommandScope scope, string langCode, CancellationToken ct = default)
    {
        var req = new BotsResetBotCommandsFunc
        {
            Scope = scope,
            LangCode = langCode,
        };
        return _client.CallAsync(req, ct);
    }
}
