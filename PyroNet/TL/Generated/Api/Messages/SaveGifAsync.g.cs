using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SaveGifAsync(IInputDocument id, bool unsave, CancellationToken ct = default)
    {
        var req = new MessagesSaveGifFunc
        {
            Id = id,
            Unsave = unsave,
        };
        return _client.CallAsync(req, ct);
    }
}
