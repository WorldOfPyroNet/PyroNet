using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReorderPinnedSavedDialogsAsync(List<IInputDialogPeer> order, bool force = false, CancellationToken ct = default)
    {
        var req = new MessagesReorderPinnedSavedDialogsFunc
        {
            Order = order,
            Force = force,
        };
        return _client.CallAsync(req, ct);
    }
}
