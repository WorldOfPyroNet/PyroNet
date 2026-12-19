using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<List<IBotPreviewMedia>> GetPreviewMediasAsync(IInputUser bot, CancellationToken ct = default)
    {
        var req = new BotsGetPreviewMediasFunc
        {
            Bot = bot,
        };
        return _client.CallAsync(req, ct);
    }
}
