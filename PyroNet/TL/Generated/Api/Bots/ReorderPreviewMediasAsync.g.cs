using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> ReorderPreviewMediasAsync(IInputUser bot, string langCode, List<IInputMedia> order, CancellationToken ct = default)
    {
        var req = new BotsReorderPreviewMediasFunc
        {
            Bot = bot,
            LangCode = langCode,
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
