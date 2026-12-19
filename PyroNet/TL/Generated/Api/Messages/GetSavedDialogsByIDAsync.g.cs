using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSavedDialogs> GetSavedDialogsByIDAsync(List<IInputPeer> ids, IInputPeer? parentPeer = null, CancellationToken ct = default)
    {
        var req = new MessagesGetSavedDialogsByIDFunc
        {
            Ids = ids,
            ParentPeer = parentPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
