using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSavedDialogs> GetPinnedSavedDialogsAsync(CancellationToken ct = default)
    {
        var req = new MessagesGetPinnedSavedDialogsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
