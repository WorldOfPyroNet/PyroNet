using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IBotPreviewMedia> AddPreviewMediaAsync(IInputUser bot, string langCode, IInputMedia media, CancellationToken ct = default)
    {
        var req = new BotsAddPreviewMediaFunc
        {
            Bot = bot,
            LangCode = langCode,
            Media = media,
        };
        return _client.CallAsync(req, ct);
    }
}
