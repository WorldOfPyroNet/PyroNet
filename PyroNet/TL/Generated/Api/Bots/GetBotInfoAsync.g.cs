using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IBotsBotInfo> GetBotInfoAsync(string langCode, IInputUser? bot = null, CancellationToken ct = default)
    {
        var req = new BotsGetBotInfoFunc
        {
            LangCode = langCode,
            Bot = bot,
        };
        return _client.CallAsync(req, ct);
    }
}
