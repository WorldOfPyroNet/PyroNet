using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SaveRecentStickerAsync(IInputDocument id, bool unsave, bool attached = false, CancellationToken ct = default)
    {
        var req = new MessagesSaveRecentStickerFunc
        {
            Id = id,
            Unsave = unsave,
            Attached = attached,
        };
        return _client.CallAsync(req, ct);
    }
}
