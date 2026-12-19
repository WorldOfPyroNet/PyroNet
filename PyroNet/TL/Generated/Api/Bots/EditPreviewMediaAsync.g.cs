using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<IBotPreviewMedia> EditPreviewMediaAsync(IInputUser bot, string langCode, IInputMedia media, IInputMedia newMedia, CancellationToken ct = default)
    {
        var req = new BotsEditPreviewMediaFunc
        {
            Bot = bot,
            LangCode = langCode,
            Media = media,
            NewMedia = newMedia,
        };
        return _client.CallAsync(req, ct);
    }
}
