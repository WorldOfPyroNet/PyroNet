using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SetChatAvailableReactionsAsync(IInputPeer peer, IChatReactions availableReactions, int? reactionsLimit = null, bool? paidEnabled = null, CancellationToken ct = default)
    {
        var req = new MessagesSetChatAvailableReactionsFunc
        {
            Peer = peer,
            AvailableReactions = availableReactions,
            ReactionsLimit = reactionsLimit,
            PaidEnabled = paidEnabled,
        };
        return _client.CallAsync(req, ct);
    }
}
