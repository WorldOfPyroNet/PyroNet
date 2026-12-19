using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IBotsPreviewInfo> GetPreviewInfoAsync(IInputUser bot, string langCode, CancellationToken ct = default)
    {
        var req = new BotsGetPreviewInfoFunc
        {
            Bot = bot,
            LangCode = langCode,
        };
        return _client.CallAsync(req, ct);
    }
}
