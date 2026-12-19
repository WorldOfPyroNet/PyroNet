using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesHighScores> GetGameHighScoresAsync(IInputPeer peer, int id, IInputUser userId, CancellationToken ct = default)
    {
        var req = new MessagesGetGameHighScoresFunc
        {
            Peer = peer,
            Id = id,
            UserId = userId,
        };
        return _client.CallAsync(req, ct);
    }
}
