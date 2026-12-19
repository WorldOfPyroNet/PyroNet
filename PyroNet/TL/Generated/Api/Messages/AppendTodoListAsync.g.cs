using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> AppendTodoListAsync(IInputPeer peer, int msgId, List<ITodoItem> list, CancellationToken ct = default)
    {
        var req = new MessagesAppendTodoListFunc
        {
            Peer = peer,
            MsgId = msgId,
            List = list,
        };
        return _client.CallAsync(req, ct);
    }
}
