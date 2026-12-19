using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IStickerSetCovered>> GetAttachedStickersAsync(IInputStickeredMedia media, CancellationToken ct = default)
    {
        var req = new MessagesGetAttachedStickersFunc
        {
            Media = media,
        };
        return _client.CallAsync(req, ct);
    }
}
