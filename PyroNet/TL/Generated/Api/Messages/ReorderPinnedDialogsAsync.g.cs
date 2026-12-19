using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReorderPinnedDialogsAsync(int folderId, List<IInputDialogPeer> order, bool force = false, CancellationToken ct = default)
    {
        var req = new MessagesReorderPinnedDialogsFunc
        {
            FolderId = folderId,
            Order = order,
            Force = force,
        };
        return _client.CallAsync(req, ct);
    }
}
