using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetInlineGameScoreAsync(IInputBotInlineMessageID id, IInputUser userId, int score, bool editMessage = false, bool force = false, CancellationToken ct = default)
    {
        var req = new MessagesSetInlineGameScoreFunc
        {
            Id = id,
            UserId = userId,
            Score = score,
            EditMessage = editMessage,
            Force = force,
        };
        return _client.CallAsync(req, ct);
    }
}
