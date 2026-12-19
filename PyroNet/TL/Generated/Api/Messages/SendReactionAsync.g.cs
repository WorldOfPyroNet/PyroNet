using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SendReactionAsync(IInputPeer peer, int msgId, bool big = false, bool addToRecent = false, List<IReaction>? reaction = null, CancellationToken ct = default)
    {
        var req = new MessagesSendReactionFunc
        {
            Peer = peer,
            MsgId = msgId,
            Big = big,
            AddToRecent = addToRecent,
            Reaction = reaction,
        };
        return _client.CallAsync(req, ct);
    }
}
