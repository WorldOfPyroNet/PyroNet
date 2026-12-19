using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> ToggleTodoCompletedAsync(IInputPeer peer, int msgId, List<int> completed, List<int> incompleted, CancellationToken ct = default)
    {
        var req = new MessagesToggleTodoCompletedFunc
        {
            Peer = peer,
            MsgId = msgId,
            Completed = completed,
            Incompleted = incompleted,
        };
        return _client.CallAsync(req, ct);
    }
}
