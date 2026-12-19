using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesHighScores> GetInlineGameHighScoresAsync(IInputBotInlineMessageID id, IInputUser userId, CancellationToken ct = default)
    {
        var req = new MessagesGetInlineGameHighScoresFunc
        {
            Id = id,
            UserId = userId,
        };
        return _client.CallAsync(req, ct);
    }
}
