using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReorderStickerSetsAsync(List<long> order, bool masks = false, bool emojis = false, CancellationToken ct = default)
    {
        var req = new MessagesReorderStickerSetsFunc
        {
            Order = order,
            Masks = masks,
            Emojis = emojis,
        };
        return _client.CallAsync(req, ct);
    }
}
