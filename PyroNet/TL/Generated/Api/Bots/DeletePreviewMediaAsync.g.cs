using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> DeletePreviewMediaAsync(IInputUser bot, string langCode, List<IInputMedia> media, CancellationToken ct = default)
    {
        var req = new BotsDeletePreviewMediaFunc
        {
            Bot = bot,
            LangCode = langCode,
            Media = media,
        };
        return _client.CallAsync(req, ct);
    }
}
