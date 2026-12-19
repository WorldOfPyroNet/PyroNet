using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> FaveStickerAsync(IInputDocument id, bool unfave, CancellationToken ct = default)
    {
        var req = new MessagesFaveStickerFunc
        {
            Id = id,
            Unfave = unfave,
        };
        return _client.CallAsync(req, ct);
    }
}
