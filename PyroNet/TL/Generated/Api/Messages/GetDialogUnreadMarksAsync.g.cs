using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IDialogPeer>> GetDialogUnreadMarksAsync(IInputPeer? parentPeer = null, CancellationToken ct = default)
    {
        var req = new MessagesGetDialogUnreadMarksFunc
        {
            ParentPeer = parentPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
