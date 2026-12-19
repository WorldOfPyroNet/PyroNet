using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesVotesList> GetPollVotesAsync(IInputPeer peer, int id, int limit, byte[]? option = null, string? offset = null, CancellationToken ct = default)
    {
        var req = new MessagesGetPollVotesFunc
        {
            Peer = peer,
            Id = id,
            Limit = limit,
            Option = option,
            Offset = offset,
        };
        return _client.CallAsync(req, ct);
    }
}
