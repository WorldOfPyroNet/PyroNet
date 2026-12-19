using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> SetBotCommandsAsync(IBotCommandScope scope, string langCode, List<IBotCommand> commands, CancellationToken ct = default)
    {
        var req = new BotsSetBotCommandsFunc
        {
            Scope = scope,
            LangCode = langCode,
            Commands = commands,
        };
        return _client.CallAsync(req, ct);
    }
}
