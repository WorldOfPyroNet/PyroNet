using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesPeerDialogs> GetPinnedDialogsAsync(int folderId, CancellationToken ct = default)
    {
        var req = new MessagesGetPinnedDialogsFunc
        {
            FolderId = folderId,
        };
        return _client.CallAsync(req, ct);
    }
}
