using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<List<IBotCommand>> GetBotCommandsAsync(IBotCommandScope scope, string langCode, CancellationToken ct = default)
    {
        var req = new BotsGetBotCommandsFunc
        {
            Scope = scope,
            LangCode = langCode,
        };
        return _client.CallAsync(req, ct);
    }
}
